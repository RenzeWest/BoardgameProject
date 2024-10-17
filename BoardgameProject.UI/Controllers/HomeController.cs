using BoardgameProject.Domain.Models;
using BoardgameProject.DomainServices;
using BoardgameProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.AspNetCore.Identity;
using BoardgameProject.Infrastructure.Repositories;

namespace BoardgameProject.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IUserRepository _userRepository;
        private readonly IGameNightRepository _gameNightRepository;

        public HomeController(ILogger<HomeController> logger, UserManager<IdentityUser> userManager, IUserRepository userRepository, IGameNightRepository gameNightRepository)
        {
            _logger = logger;
            _userManager = userManager;
            _userRepository = userRepository;
            _gameNightRepository = gameNightRepository;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null) return RedirectToAction("Login", "Account");
            
            int userId = _userRepository.GetUserByIdentityKey(user.Id).UserId;

            var gameNights = _gameNightRepository.GetAllGameNightsForIndex(userId).ToList();

            return View(gameNights);
        }

        public async Task<IActionResult> MyGameNights()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null) return RedirectToAction("Login", "Account");

            int userId = _userRepository.GetUserByIdentityKey(user.Id).UserId;

            var gameNights = _gameNightRepository.GetAllCreatedGameNights(userId).ToList();

            return View(gameNights);
        }

        public async Task<IActionResult> EnrolledGameNights()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null) return RedirectToAction("Login", "Account");

            int userId = _userRepository.GetUserByIdentityKey(user.Id).UserId;

            var gameNights = _gameNightRepository.GetAllEnrolledGameNights(userId).ToList();

            return View(gameNights);
        }





        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
