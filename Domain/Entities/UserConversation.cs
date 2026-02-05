namespace ChatAppServer.Domain.Entities
{
    public class UserConversation
    {
        public Guid UserConversationId { get; set; }
        public Guid UserId { get; set; }
        public Guid ConversationId { get; set; }
        public User? User { get; set; }
        public Conversation? Conversation { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
