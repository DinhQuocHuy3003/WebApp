using ChatAppServer.Application.IRepositories;
using ChatAppServer.Domain.Entities;

namespace ChatAppServer.Infrastructure.Repositories
{
    public class MessageRepository : GenericRepository<Message>, IMessageRepository
    {
        public MessageRepository(AppDbContext context) : base(context)
        {
        }
    }
}
