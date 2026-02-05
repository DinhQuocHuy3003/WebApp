using Microsoft.AspNetCore.Hosting;
using ChatAppServer.Application.DTOs;
using ChatAppServer.Application.IServices;
using ChatAppServer.Application.Responses;
using ChatAppServer.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System.Xml;

namespace ChatAppServer.Application.Services
{
    public class MessageService : IMessageService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _env;

        public MessageService(IUnitOfWork unitOfWork, IWebHostEnvironment env)
        {
            _unitOfWork = unitOfWork;
            _env = env;
        }

        public async Task<ApiResponse> CreateMessageAsync(MessageDTO dto)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                var user = await _unitOfWork.Users.GetAsync(x => x.UserId == dto.UserId);
                if (user == null) return response.SetNotFound("User not found");
                var conservation = await _unitOfWork.Conversations.GetAsync((x => x.ConversationId == dto.ConversationId));
                if (conservation == null) return response.SetNotFound("Conversation not found");

                bool hasText = !string.IsNullOrWhiteSpace(dto.Content);
                bool hasFile = dto.File != null;
                bool hasEmotion = dto.Emotion != null;

                int count = (hasText ? 1 : 0) + (hasFile ? 1 : 0) + (hasEmotion ? 1 : 0);
                if (count != 1)
                {
                    return response.SetBadRequest(
                        "Message must contain exactly one of: content, file, or emotion");
                }
                var message = new Message
                {
                    MessageId = Guid.NewGuid(),
                    UserId = user.UserId,
                    ConversationId = conservation.ConversationId,
                    UserName = user.UserName,
                };

                if (hasText)
                {
                    message.Content = dto.Content;
                    message.Type = MessageType.Text;
                }
                // 📁 FILE
                else if (hasFile)
                {
                    var uploads = Path.Combine(_env.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploads);

                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.File!.FileName)}";
                    var filePath = Path.Combine(uploads, fileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await dto.File.CopyToAsync(stream);

                    message.Content = $"/uploads/{fileName}"; // 👈 Content = fileUrl
                    message.FileName = dto.File.FileName;
                    message.Type = GetMessageType(dto.File);
                }
                // 😊 EMOTION
                else if (hasEmotion)
                {
                    message.Content = dto.Emotion!.ToString(); // 👈 Content = emotion
                    message.Type = MessageType.Emotion;
                }

                await _unitOfWork.Messages.AddAsync(message);
                await _unitOfWork.SaveChangeAsync();
                return response.SetOk(message);
            }
            catch (Exception ex)
            {
                return response.SetBadRequest(message: ex.Message);
            }
        }

        private MessageType GetMessageType(IFormFile file)
        {
            var ext = Path.GetExtension(file.FileName).ToLower();

            return ext switch
            {
                ".jpg" or ".png" or ".jpeg" => MessageType.Image,
                ".mp4" => MessageType.Video,
                ".pdf" => MessageType.Pdf,
                _ => MessageType.Text
            };
        }
    }
}
