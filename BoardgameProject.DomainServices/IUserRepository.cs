using BoardgameProject.Domain.Models;

namespace BoardgameProject.DomainServices
{
    public interface IUserRepository
    {
        public IEnumerable<User> GetAllUsers();
        public User GetUserById(int userID);

        public void AddUser(User user);

        public User GetUserByIdentityKey(string identityKey);
    }
}
