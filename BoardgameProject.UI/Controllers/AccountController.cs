using BoardgameProject.Domain.Enumerations;
using BoardgameProject.Domain.Models;
using BoardgameProject.DomainServices;
using BoardgameProject.UI.Models;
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
        public IActionResult Login()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registerViewModel)
        {

            Console.WriteLine(registerViewModel.IsAlcoholFree);

            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                ModelState.AddModelError("", "Already signed in.");
            }

            if (ModelState.IsValid) {              

                var user = new IdentityUser()
                {
                    UserName = registerViewModel.EmailAddress,
                    Email = registerViewModel.EmailAddress
                };

                var registerResult = await _userManager.CreateAsync(user, registerViewModel.Password);

                if (registerResult.Succeeded) {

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

                    return RedirectToAction(nameof(Login));

                }

                foreach (var error in registerResult.Errors) ModelState.AddModelError(error.Code, error.Description);
                return View();

            }
            else return View();



        }


    }
}
