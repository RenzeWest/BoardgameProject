using BoardgameProject.Domain.Models;
using BoardgameProject.DomainServices;
using BoardgameProject.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace BoardgameProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUserRepository _userRepository;

        public HomeController(ILogger<HomeController> logger, IUserRepository userRepository)
        {
            _logger = logger;
            _userRepository = userRepository;
        }

        public IActionResult Index()
        {
            var users = _userRepository.GetAllUsers();

            foreach (User user in users) Console.WriteLine("UserId: {0}\nVoornaam: {1}\nAchternaam: {2}", user.UserId, user.FirstName, user.LastName);

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
