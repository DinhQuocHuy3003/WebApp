using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatAppServer.Domain.Entities
{
    public class Conversation
    {
        public Guid ConversationId { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public List<UserConversation>? UserConversations { get; set; }
        public List<Message>? Messages { get; set; }
    }
}
