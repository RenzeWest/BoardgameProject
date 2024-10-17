using BoardgameProject.Domain.Models;

namespace BoardgameProject.DomainServices
{
    public interface IGameNightRepository
    {

        public int AddGameNight(GameNight gameNightToAdd, Game game1, Game? game2, Game? game3);

        public void AddGameToGameNight(GameNight gameNight, Game game);

        public GameNight? GetGameNightById(int gameNightId);

        public IEnumerable<GameNight> GetAllGameNights();
        public IEnumerable<GameNight> GetAllGameNightsWhereNotTheOwner(int userId);
        public IEnumerable<GameNight> GetAllEnrolledGameNights(int userId);
    }
}
