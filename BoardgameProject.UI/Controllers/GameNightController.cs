using BoardgameProject.Domain.Models;
using BoardgameProject.DomainServices;
using BoardgameProject.Infrastructure.Repositories;
using BoardgameProject.UI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BoardgameProject.UI.Controllers
{
    [Authorize]
    public class GameNightController : Controller
    {

        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IGameRepository _gameRepository;
        private readonly IUserRepository _userRepository;
        private readonly IGameNightRepository _gameNightRepository;

        public GameNightController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, RoleManager<IdentityRole> roleManager, IGameRepository gameRepository, IUserRepository userRepository, IGameNightRepository gameNightRepository)
        {
            this._userManager = userManager;
            this._signInManager = signInManager;
            this._roleManager = roleManager;
            this._gameRepository = gameRepository;
            this._userRepository = userRepository;
            this._gameNightRepository = gameNightRepository;
        }


        [HttpGet]
        public async Task<IActionResult> GameNightForm()
        {
            // User should be 18+ To beable to acces the gamenight form
            bool userIsOldEnough = await IsOlderThanEightteen();
            if (!userIsOldEnough) return RedirectToAction("UserNotOldEnough", "GameNight");

            GameNightFormViewModel gameNightFormViewModel = new GameNightFormViewModel() { AvailableGames = _gameRepository.GetAllGames().ToList() };

            return View(gameNightFormViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> GameNightForm(GameNightFormViewModel gameNightFormViewModel)
        {

            // User should be 18+ To beable to acces the gamenight form
            bool userIsOldEnough = await IsOlderThanEightteen();
            if (!userIsOldEnough) return RedirectToAction("UserNotOldEnough", "GameNight");

            // Check if date is in the future
            if (gameNightFormViewModel.DateTimeEvent < DateTime.Now) ModelState.AddModelError("DateTimeEvent", "U kan geen datum in het verleden kiezen...");

            if (!gameNightFormViewModel.OnlyPeopleOlderThanEightteen)
            {
                // Check if alcoholic food is present, if so only people older than 18 can take part
                if (gameNightFormViewModel.AlcoholicFoodPresent) ModelState.AddModelError("ShouldBeEighteenPlus", "U heeft aangegeven dat er alcohol aanwezig is. Dan moet u ook aangeven dat alleen mensen boven de 18 aanwezig mogen zijn...");

                // Do the same for games
                gameNightFormViewModel.AvailableGames = _gameRepository.GetAllGames().ToList();
                
                Game game1 = gameNightFormViewModel.AvailableGames.Where(g => g.GameId == gameNightFormViewModel.GameId1).First();
                Game? game2 = gameNightFormViewModel.AvailableGames.Where(g => g.GameId == gameNightFormViewModel.GameId2).FirstOrDefault();
                Game? game3 = gameNightFormViewModel.AvailableGames.Where(g => g.GameId == gameNightFormViewModel.GameId3).FirstOrDefault();

                if (game1.IsEightteenPlus || (game2 is not null && game2.IsEightteenPlus) || (game3 is not null && game3.IsEightteenPlus)) ModelState.AddModelError("ShouldBeEighteenPlus", "U heeft aangegeven dat er 18+ spellen aanwezig zijn. Dan moet u ook aangeven dat alleen mensen boven de 18 aanwezig mogen zijn...");
            
            }

            // Check if multiple of the same game have been selected
            if (gameNightFormViewModel.GameId1 == gameNightFormViewModel.GameId2 || gameNightFormViewModel.GameId1 == gameNightFormViewModel.GameId3 || (gameNightFormViewModel.GameId2 == gameNightFormViewModel.GameId3 && gameNightFormViewModel.GameId2 != 0 && gameNightFormViewModel.GameId3 != 0)) ModelState.AddModelError("SameGameSelected", "U heeft de zelfde spel meerdere keren geselecteerd...");

            // Model is valid, so add the game
            if (ModelState.IsValid) {

                // Get the currect user
                var identityUser = await _userManager.GetUserAsync(User);
                User user = _userRepository.GetUserByIdentityKey(identityUser!.Id);

                GameNight newGameNight = new GameNight()
                {
                    HostedOnDateTime = gameNightFormViewModel.DateTimeEvent,
                    Street = gameNightFormViewModel.StreetName,
                    HouseNumber = gameNightFormViewModel.HouseNumber,
                    City = gameNightFormViewModel.City,
                    MaxPlayers = gameNightFormViewModel.MaxAmountOfParicipants,
                    AvailableFood = gameNightFormViewModel.FoodInformation,
                    HasLactoseFreeFood = gameNightFormViewModel.LactoseFreeFoodAvailable,
                    HasVeganFood = gameNightFormViewModel.VeganFreeFoodAvailable,
                    HasNutFreeFood = gameNightFormViewModel.NutFreeFoodAvailable,
                    HasAlcoholDrinks = gameNightFormViewModel.AlcoholicFoodPresent,
                    OrganiserId = user.UserId

                };

                Console.WriteLine("HostedTime {0}; Street {1}; HouseNumber {2}; MaxPlayers {3}; AvailableFood {4}; HasLac {5}, hasVeg {6}, hasNut {7}, hasAlc {8}, orgId {9}", newGameNight.HostedOnDateTime, newGameNight.Street, newGameNight.HouseNumber, newGameNight.MaxPlayers, newGameNight.AvailableFood
                    , newGameNight.HasLactoseFreeFood, newGameNight.HasVeganFood, newGameNight.HasNutFreeFood, newGameNight.HasAlcoholDrinks, newGameNight.OrganiserId);

                int gameNightId = _gameNightRepository.AddGameNight(newGameNight);
                Console.WriteLine(gameNightId);

                var gameNight = _gameNightRepository.GetGameNightById(gameNightId);
                if (gameNight == null )
                {
                    Console.WriteLine("Er is iets fout gegaan...");
                    return View(gameNightFormViewModel);
                }

                // Now add the games
                Game game1 = gameNightFormViewModel.AvailableGames.Where(g => g.GameId == gameNightFormViewModel.GameId1).First();
                Game? game2 = gameNightFormViewModel.AvailableGames.Where(g => g.GameId == gameNightFormViewModel.GameId2).FirstOrDefault();
                Game? game3 = gameNightFormViewModel.AvailableGames.Where(g => g.GameId == gameNightFormViewModel.GameId3).FirstOrDefault();
                
                _gameNightRepository.AddGameToGameNight(gameNight, game1);
                if (game2 is not null) _gameNightRepository.AddGameToGameNight(gameNight, game2);
                if (game3 is not null) _gameNightRepository.AddGameToGameNight(gameNight, game3);

                return RedirectToAction("Index", "Home");
            }

            if (gameNightFormViewModel.OnlyPeopleOlderThanEightteen) gameNightFormViewModel.AvailableGames = _gameRepository.GetAllGames().ToList(); // Add the list only if this is true. Otherwise it already has been added

            return View(gameNightFormViewModel);
        }

        [HttpGet]
        public IActionResult UserNotOldEnough() => View();


        public async Task<bool> IsOlderThanEightteen() {
            var identityUser = await _userManager.GetUserAsync(User);
            User user = _userRepository.GetUserByIdentityKey(identityUser!.Id);

            return user.DateOfBirth < DateOnly.FromDateTime(DateTime.Now).AddYears(-18); 
        }
    }
}
