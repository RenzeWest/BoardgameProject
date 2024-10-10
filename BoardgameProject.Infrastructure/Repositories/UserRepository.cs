using BoardgameProject.Domain.Models;
using BoardgameProject.DomainServices;

namespace BoardgameProject.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DatabaseContext _databaseContext;
        public UserRepository(DatabaseContext databaseContext) {
            this._databaseContext = databaseContext;
        }
        public IEnumerable<User> GetAllUsers()
        {
            return _databaseContext.Users;
        }

        public IEnumerable<User> GetUserById(int userID)
        {
            throw new NotImplementedException();
        }
    }
}
