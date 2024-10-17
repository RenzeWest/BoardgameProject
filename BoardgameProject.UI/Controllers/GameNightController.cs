using BoardgameProject.Domain.Models;
using BoardgameProject.DomainServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BoardgameProject.UI.Controllers
{
    public class GameNightController : Controller
    {

        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IGameRepository _gameRepository;

        public GameNightController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, RoleManager<IdentityRole> roleManager, IGameRepository gameRepository)
        {
            this._userManager = userManager;
            this._signInManager = signInManager;
            this._roleManager = roleManager;
            this._gameRepository = gameRepository;
        }


        [HttpGet]
        public IActionResult GameNightForm()
        {
            List<Game> availableGames = _gameRepository.GetAllGames().ToList();

            return View(availableGames);
        }
    }
}
