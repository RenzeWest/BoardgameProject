using BoardgameProject.Domain.Models;

namespace BoardgameProject.DomainServices
{
    public interface IUserRepository
    {
        public IEnumerable<User> GetAllUsers();
        public IEnumerable<User> GetUserById(int userID);
    }
}
