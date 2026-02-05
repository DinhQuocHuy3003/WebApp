using ChatAppServer.Application.IRepositories;
using ChatAppServer.Domain.Entities;

namespace ChatAppServer.Infrastructure.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }
    }
}
