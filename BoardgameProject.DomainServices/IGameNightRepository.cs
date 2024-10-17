using BoardgameProject.Domain.Models;

namespace BoardgameProject.DomainServices
{
    public interface IGameNightRepository
    {

        public int AddGameNight(GameNight gameNightToAdd);

        public void AddGameToGameNight(GameNight gameNight, Game game);

        public GameNight? GetGameNightById(int gameNightId);
    }
}
