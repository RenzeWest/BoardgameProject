using BoardgameProject.Domain.Enumerations;
using BoardgameProject.Domain.Models;
using BoardgameProject.DomainServices;
using BoardgameProject.UI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BoardgameProject.UI.Controllers
{
    public class AccountController : Controller
    {

        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IUserRepository _userRepository;

        public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, RoleManager<IdentityRole> roleManager, IUserRepository userRepository) { 
            this._userManager = userManager;
            this._signInManager = signInManager;
            this._roleManager = roleManager;
            this._userRepository = userRepository;
        }


        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? EmailAddress)
        {
            Console.WriteLine(EmailAddress);
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel loginViewModel)
        {

            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(loginViewModel.EmailAddress);

                if (user != null)
                {
                    await _signInManager.SignOutAsync();

                    if ((await _signInManager.PasswordSignInAsync(user, loginViewModel.Password, false, false)).Succeeded) return Redirect(loginViewModel?.ReturnUrl ?? "/");

                }
                
                // Of de gebruiker bestaat niet of het wachtwoord is incorrect
                ModelState.AddModelError("LoginError", "Het opgegeven wachtwoord of emailadres is incorrect...");

            }
            
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register() => View();

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterViewModel registerViewModel)
        {

            if (User.Identity != null && User.Identity.IsAuthenticated) ModelState.AddModelError("", "Already signed in.");

            if (ModelState.IsValid) {

                // Check if the passwords match
                if (!registerViewModel.Password.Equals(registerViewModel.PasswordConfirmation)) 
                {
                    ModelState.AddModelError("PasswordConfirmation", "De opgegeven wachtwoorden komen niet overeen...");
                    return View();

                }

                // Check date of birth (Older than 18)
                if (registerViewModel.DateOfBirth > DateOnly.FromDateTime(DateTime.Now).AddYears(-18)) // Gebruiker is jonger dan 18, wat mag zolang niet jonger dan 16 en aangegeven heeft geen alcohol te mogen...
                {
                    if (registerViewModel.DateOfBirth > DateOnly.FromDateTime(DateTime.Now).AddYears(-16)) // Gebruiker is jonger dan 16
                    {
                        ModelState.AddModelError("DateOfBirth", "U moet minimaal 16 jaar zijn om deze website te gebruiken");
                        return View();

                    } else if (!registerViewModel.IsAlcoholFree) // Heeft niet opgegeven dat hij geen alcohol mag
                    {
                        ModelState.AddModelError("IsAlcoholFree", "U heeft aangegeven jonger te zijn dan 18. U moet dan opgeven dat u geen alcohol mag.");
                        return View();

                    }

                }

                var user = new IdentityUser()
                {
                    UserName = registerViewModel.EmailAddress,
                    Email = registerViewModel.EmailAddress
                };

                var registerResult = await _userManager.CreateAsync(user, registerViewModel.Password);

                if (registerResult.Succeeded) {

                    // Get the right gender
                    Gender userGender;
                    if (registerViewModel.Gender == "M") userGender = Gender.M;
                    else if (registerViewModel.Gender == "F") userGender = Gender.V;
                    else userGender = Gender.X;

                    User newUser = new User()
                    {
                        IdentityKey = user.Id, // Get the identity key
                        EmailAddress = registerViewModel.EmailAddress,
                        FirstName = registerViewModel.FirstName,
                        LastName = registerViewModel.LastName,
                        Gender = userGender,
                        Street = registerViewModel.StreetName,
                        HouseNumber = registerViewModel.HouseNumber,
                        City = registerViewModel.City,
                        DateOfBirth = registerViewModel.DateOfBirth,
                        IsLactoseFree = registerViewModel.IsLactoseFree,
                        IsVegan = registerViewModel.IsVegan,
                        IsNutFree = registerViewModel.IsNutFree,
                        IsAlcoholFree = registerViewModel.IsAlcoholFree,
                    };

                    _userRepository.AddUser(newUser);

                    return RedirectToAction(nameof(Login), new { EmailAddress = newUser.EmailAddress});

                }

                // Handle posible errors
                foreach (var error in registerResult.Errors)
                {
                    if (error.Code.Equals("PasswordTooShort")) ModelState.AddModelError("Password", "Wachtwoord moet minimaal 5 tekens lang zijn...");
                    else if (error.Code.Equals("DuplicateEmail") || error.Code.Equals("DuplicateUserName")) ModelState.AddModelError("EmailAddress", "Dit emailadres is al in gebruik");
                    else ModelState.AddModelError(error.Code, error.Description);

                }

            }
            
            // There were errors
            return View(); 

        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));

        }


    }
}
