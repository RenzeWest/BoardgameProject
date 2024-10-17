using BoardgameProject.Domain.Models;
using BoardgameProject.DomainServices;

namespace BoardgameProject.Infrastructure.Repositories
{
    public class GameRepository : IGameRepository
    {
        private readonly DatabaseContext _databaseContext;
        public GameRepository(DatabaseContext databaseContext) { this._databaseContext = databaseContext; }

        public IEnumerable<Game> GetAllGames() => _databaseContext.Games;
    }
}
