using Microsoft.AspNetCore.Mvc;
using BoardgameProject.Domain.Models;
using BoardgameProject.DomainServices;

namespace BoardgameProject.WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GameNightController : ControllerBase
    {

        protected readonly IGameNightRepository _gameNightRepository;

        public GameNightController(IGameNightRepository gameNightRepository) 
        { 
            _gameNightRepository = gameNightRepository;
        }

        [HttpGet(Name = "GetGameNights")]
        public IEnumerable<GameNight> Get()
        {
            return _gameNightRepository.GetAllGameNights();
        }
    }
}
