using BoardgameProject.Domain.Models;

namespace BoardgameProject.DomainServices
{
    public interface IGameRepository
    {

        public IEnumerable<Game> GetAllGames();
    }
}
