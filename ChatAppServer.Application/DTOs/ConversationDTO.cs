namespace ChatAppServer.Application.DTOs
{
    public class ConversationDTO
    {
        public List<Guid> UserIds { get; set; }
        public string Name { get; set; }
    }
}
