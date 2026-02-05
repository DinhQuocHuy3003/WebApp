using ChatAppServer.Application.IRepositories;
using ChatAppServer.Domain.Entities;

namespace ChatAppServer.Infrastructure.Repositories
{
    public class ConversationRepository : GenericRepository<Conversation>, IConversationRepository
    {
        public ConversationRepository(AppDbContext context) : base(context)
        {
        }
    }
}
