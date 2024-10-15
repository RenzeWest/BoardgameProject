using BoardgameProject.Domain.Models;
using BoardgameProject.DomainServices;

namespace BoardgameProject.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DatabaseContext _databaseContext;
        public UserRepository(DatabaseContext databaseContext) { this._databaseContext = databaseContext; }


        public IEnumerable<User> GetAllUsers() { return _databaseContext.Users; }

        public User GetUserById(int userId) { return _databaseContext.Users.Where(u => u.UserId == userId).FirstOrDefault(); }

        public void AddUser(User user)
        {
            _databaseContext.Users.Add(user);
            _databaseContext.SaveChanges();

        }

        public User GetUserByIdentityKey(string identityKey)
        {
            return _databaseContext.Users.Where(u => u.IdentityKey == identityKey).FirstOrDefault();
        }
    }
}
