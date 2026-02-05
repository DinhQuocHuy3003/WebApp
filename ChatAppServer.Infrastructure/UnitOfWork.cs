using ChatAppServer.Application;
using ChatAppServer.Application.IRepositories;
using ChatAppServer.Infrastructure.Repositories;

namespace ChatAppServer.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private AppDbContext _context;

        public IUserRepository Users { get; set; }
        public IMessageRepository Messages { get; set; }
        public IConversationRepository Conversations { get; set; }
        public IUserConversationRepository UsersConversations { get; set; }
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Users = new UserRepository(context);
            Conversations = new ConversationRepository(context);
            Messages = new MessageRepository(context);
            UsersConversations = new UserConversationRepository(context);
        }

        public async Task SaveChangeAsync()
        {
            try
            {
                await _context.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                throw new Exception(message: ex.Message);
            }
        }
    }
}
