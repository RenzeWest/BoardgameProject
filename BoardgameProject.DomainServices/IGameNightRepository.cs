using BoardgameProject.Domain.Models;

namespace BoardgameProject.DomainServices
{
    public interface IGameNightRepository
    {

        public int AddGameNight(GameNight gameNightToAdd, Game game1, Game? game2, Game? game3);

        public void AddGameToGameNight(GameNight gameNight, Game game);

        public GameNight? GetGameNightById(int gameNightId);

        public IEnumerable<GameNight> GetAllGameNights();
        // User should not be creator, or enrolled. Game night should not be in the past
        public IEnumerable<GameNight> GetAllGameNightsForIndex(int userId);
        public IEnumerable<GameNight> GetAllEnrolledGameNights(int userId);

        public IEnumerable<GameNight> GetAllCreatedGameNights(int userId);
    }
}
