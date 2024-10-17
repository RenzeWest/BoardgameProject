using BoardgameProject.Domain.Models;
using BoardgameProject.DomainServices;

namespace BoardgameProject.Infrastructure.Repositories
{
    public class GameNightRepository : IGameNightRepository
    {

        private readonly DatabaseContext _databaseContext;
        public GameNightRepository(DatabaseContext databaseContext) { this._databaseContext = databaseContext; }

        public int AddGameNight(GameNight gameNightToAdd)
        {
            _databaseContext.Add(gameNightToAdd);
            _databaseContext.SaveChanges();

            return gameNightToAdd.GameNightId;
        }

        public void AddGameToGameNight(GameNight gameNight, Game game)
        {
            Game toAddTo = _databaseContext.Games.Where(g => g.GameId == game.GameId).First();
            toAddTo.PlayedAt.Add(gameNight);
            _databaseContext.SaveChanges();

        }

        public GameNight? GetGameNightById(int gameNightId) => _databaseContext.GameNights.Where(gn => gn.GameNightId == gameNightId).FirstOrDefault();
        
    }
}
