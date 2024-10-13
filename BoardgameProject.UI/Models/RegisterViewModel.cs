using BoardgameProject.Domain.Enumerations;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BoardgameProject.UI.Models
{
    public class RegisterViewModel
    {

        // Login info
        [Required(ErrorMessage = "Vul alstublieft een geldig emailadres in...")]
        [EmailAddress(ErrorMessage = "Vul alstublieft een geldig emailadres in...")]
        public string EmailAddress { get; set; } = null!;
        [Required(ErrorMessage = "Vul een wachtwoord in alstublieft...")]
        [PasswordPropertyText]
        public string Password { get; set; } = null!;
        [Required(ErrorMessage = "Herhaal alstublieft uw wachtwoord...")]
        [PasswordPropertyText]
        public string PasswordConfirmation { get; set; } = null!;

        // Personal info
        [Required(ErrorMessage = "Vul alstublieft een voornaam in...")]
        public string FirstName { get; set; } = null!;
        [Required(ErrorMessage = "Vul alstublieft een achternaam in...")]
        public string LastName { get; set; } = null!;
        [Required(ErrorMessage = "Vul alstublieft een geslacht in...")]
        public string Gender { get; set; } = null!;
        [Required(ErrorMessage = "Vul alstublieft een geboorte datum in...")]
        public DateOnly DateOfBirth { get; set; }

        // Address info
        [Required(ErrorMessage = "Vul alstublieft een straatnaam in...")]
        public string StreetName { get; set; } = null!;
        [Range(0, 10000, ErrorMessage = "Vul alstublieft een geldig huisnummer in...")]
        [Required(ErrorMessage = "Vul alstublieft een huisnummer in...")]
        public int HouseNumber { get; set; }
        [Required(ErrorMessage = "Vul alstublieft een woonplaats in...")]
        public string City { get; set; } = null!;

        // Allergene info
        [Required(ErrorMessage = "Vul alstublieft een lactose voorkeur in...")]
        public bool IsLactoseFree { get; set; }
        [Required(ErrorMessage = "Vul alstublieft een vegan voorkeur in...")]
        public bool IsVegan { get; set; }
        [Required(ErrorMessage = "Vul alstublieft een noot voorkeur in...")]
        public bool IsNutFree { get; set; }
        [Required(ErrorMessage = "Vul alstublieft een alcohol voorkeur in...")]
        public bool IsAlcoholFree { get; set; }

    }
}
