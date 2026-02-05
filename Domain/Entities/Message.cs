namespace ChatAppServer.Domain.Entities
{
    public class Message
    {
        public Guid MessageId { get; set; }
        public string Content { get; set; }
        public MessageType? Type { get; set; }
        public EmotionType? EmotionType { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public string? FileName { get; set; }
        public string UserName { get; set; }
        public Guid UserId { get; set; }
        public User? User { get; set; }
        public Guid ConversationId { get; set; }
        public Conversation? Conversation { get; set; }
    }

    public enum MessageType
    {
        Text,
        Image,
        Video,
        Pdf,
        Emotion
    }

    public enum EmotionType
    {
        Neutral,
        Happy,
        Sad,
        Angry,
        Excited,
        Confused,
        Friendly,
        Serious
    }
}
