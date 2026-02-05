namespace ChatAppServer.Domain.Entities
{
    public class User
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public List<UserConversation>? UserConversations { get; set; }
        public List<Message>? Messages { get; set; }
    }
}
