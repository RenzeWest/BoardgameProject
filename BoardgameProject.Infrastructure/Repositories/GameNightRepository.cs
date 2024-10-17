using BoardgameProject.Domain.Models;
using BoardgameProject.DomainServices;
using Microsoft.EntityFrameworkCore;

namespace BoardgameProject.Infrastructure.Repositories
{
    public class GameNightRepository : IGameNightRepository
    {

        private readonly DatabaseContext _databaseContext;
        public GameNightRepository(DatabaseContext databaseContext) { this._databaseContext = databaseContext; }

        public int AddGameNight(GameNight gameNightToAdd, Game game1, Game? game2, Game? game3)
        {
            _databaseContext.Add(gameNightToAdd);
            gameNightToAdd.PlayedGames.Add(game1);
            if (game2 is not null) gameNightToAdd.PlayedGames.Add(game2);
            if (game3 is not null) gameNightToAdd.PlayedGames.Add(game3);

            _databaseContext.SaveChanges();

            return gameNightToAdd.GameNightId;
        }

        public void AddGameToGameNight(GameNight gameNight, Game game)
        {
            Game toAddTo = _databaseContext.Games.Where(g => g.GameId == game.GameId).First();
            toAddTo.PlayedAt.Add(gameNight);
            _databaseContext.SaveChanges();

        }

        public IEnumerable<GameNight> GetAllCreatedGameNights(int userId) => _databaseContext.GameNights.Where( gn => gn.OrganiserId == userId).Include(gn => gn.Organiser).Include(gn => gn.PlayedGames).Include(gn => gn.Enrollments);
        public IEnumerable<GameNight> GetAllEnrolledGameNights(int userId) => _databaseContext.GameNights.Where(gn => gn.Enrollments.Any(e => e.UserId == userId)).Include(gn => gn.Organiser).Include(gn => gn.PlayedGames).Include(gn => gn.Enrollments);
        

        public IEnumerable<GameNight> GetAllGameNights() => _databaseContext.GameNights.Include(gn => gn.Organiser).Include(gn => gn.PlayedGames).Include(gn => gn.Enrollments);

        public IEnumerable<GameNight> GetAllGameNightsForIndex(int userId) => _databaseContext.GameNights.Where(gn => gn.OrganiserId != userId && (!gn.Enrollments.Any() || gn.Enrollments.Any(e => e.UserId != userId)) && gn.HostedOnDateTime > DateTime.Now).Include(gn => gn.Organiser).Include(gn => gn.PlayedGames).Include(gn => gn.Enrollments);
        

        public GameNight? GetGameNightById(int gameNightId) => _databaseContext.GameNights.Where(gn => gn.GameNightId == gameNightId).Include(gn => gn.Organiser).Include(gn => gn.PlayedGames).Include(gn => gn.Enrollments).FirstOrDefault();
        
    }
}
