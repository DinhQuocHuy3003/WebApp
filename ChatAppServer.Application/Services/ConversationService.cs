using ChatAppServer.Application.DTOs;
using ChatAppServer.Application.IServices;
using ChatAppServer.Application.Responses;
using ChatAppServer.Domain.Entities;

namespace ChatAppServer.Application.Services
{
    public class ConversationService : IConversationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ConversationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse> CreateConversationAsync(ConversationDTO dto)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                var conversation = new Conversation
                {
                    ConversationId = Guid.NewGuid(),
                    Name = dto.Name,
                };
                await _unitOfWork.Conversations.AddAsync(conversation);
                await _unitOfWork.SaveChangeAsync();

                List<UserConversation> userConversations = new List<UserConversation>();
                foreach (var userId in dto.UserIds)
                {
                    var user = await _unitOfWork.Users.GetAsync(x => x.UserId == userId);
                    if (user == null) return response.SetNotFound("User not found");
                    userConversations.Add(new UserConversation
                    {
                        UserConversationId = Guid.NewGuid(),
                        UserId = userId,
                        ConversationId = conversation.ConversationId,
                    });
                }
                await _unitOfWork.UsersConversations.AddRangeAsync(userConversations);
                await _unitOfWork.SaveChangeAsync();
                return response.SetOk("Conversation created success");
            }
            catch (Exception ex)
            {
                return response.SetBadRequest(message: ex.Message);
            }
        }
    }
}
