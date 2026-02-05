using ChatAppServer.Application.IRepositories;

namespace ChatAppServer.Application
{
    public interface IUnitOfWork
    {
        public IUserRepository Users { get; }
        public IMessageRepository Messages { get; }
        public IConversationRepository Conversations { get; set; }
        public IUserConversationRepository UsersConversations { get; set; }
        Task SaveChangeAsync();
    }
}
