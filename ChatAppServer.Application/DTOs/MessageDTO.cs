using ChatAppServer.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace ChatAppServer.Application.DTOs
{
    public class MessageDTO
    {
        public string Content { get; set; }
        public IFormFile? File { get; set; }
        public EmotionType? Emotion { get; set; }
        public Guid ConversationId { get; set; }
        public Guid UserId { get; set; }
    }
}
