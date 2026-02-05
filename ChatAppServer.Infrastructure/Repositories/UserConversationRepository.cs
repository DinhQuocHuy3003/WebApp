using ChatAppServer.Application.IRepositories;
using ChatAppServer.Domain.Entities;

namespace ChatAppServer.Infrastructure.Repositories
{
    public class UserConversationRepository : GenericRepository<UserConversation>, IUserConversationRepository
    {
        public UserConversationRepository(AppDbContext context) : base(context)
        {
        }
    }
}
