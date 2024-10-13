using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BoardgameProject.UI.Models
{
    public class LoginViewModel
    {

        [Required(ErrorMessage = "Vul alstublief een emailadres in...")]
        public string EmailAddress { get; set; } = null!;

        [Required(ErrorMessage = "Vul alstublieft een wachtwoord in...")]
        [PasswordPropertyText]
        public string Password { get; set; } = null!;

        public string? ReturnUrl { get; set; } = "/";
    }
}
