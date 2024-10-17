using BoardgameProject.Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace BoardgameProject.UI.Models
{
    public class GameNightFormViewModel
    {
        // Form fields
        [Required(ErrorMessage = "U moet een datum kiezen voor de avond...")]
        public DateTime DateTimeEvent { get; set; } = new DateTime(DateTime.Now.AddDays(2).Year, DateTime.Now.AddDays(2).Month, DateTime.Now.AddDays(2).Day, DateTime.Now.AddDays(2).Hour, DateTime.Now.AddDays(2).Minute, 0);

        [Required(ErrorMessage = "U moet een maximaal aantal deelnemers kiezen...")]
        [Range(2, 10000, ErrorMessage = "U moet minimaal 2 deelnemers toelaten...")]
        public int MaxAmountOfParicipants { get; set; } = 2;

        [Required(ErrorMessage = "U moet aangeven of de avond 18+ is of niet...")]
        public bool OnlyPeopleOlderThanEightteen { get; set; }

        [Required(ErrorMessage = "U moet een straat naam opgeven...")]
        public string StreetName { get; set; } = null!;

        [Required(ErrorMessage = "U moet een huisnummer opgeven...")]
        [Range(0, 10000, ErrorMessage = "Vul alstublieft een geldig huisnummer in...")]
        public int HouseNumber { get; set; } = 1;

        [Required(ErrorMessage = "U moet een stad opgeven...")]
        public string City { get; set; } = null!;

        [Required(ErrorMessage = "U moet informatie over het voedsel opgeven...")]
        public string FoodInformation { get; set; } = null!;

        [Required(ErrorMessage = "U moet aangeven of er lactose vrij eten aanwezig is...")] // deze error wordt als het goed is niet getoond...
        public bool LactoseFreeFoodAvailable { get; set; }

        [Required(ErrorMessage = "U moet aangeven of er noten vrij eten aanwezig is...")] // deze error wordt als het goed is niet getoond...
        public bool NutFreeFoodAvailable { get; set; }

        [Required(ErrorMessage = "U moet aangeven of er vegan eten aanwezig is...")] // deze error wordt als het goed is niet getoond...
        public bool VeganFreeFoodAvailable { get; set; }

        [Required(ErrorMessage = "U moet aangeven of er alcohilisch eten aanwezig is...")] // deze error wordt als het goed is niet getoond...
        public bool AlcoholicFoodPresent { get; set; }

        [Required(ErrorMessage = "U moet minimaal 1 spel kiezen")]
        public int GameId1 { get; set; }
        public int GameId2 { get; set; }
        public int GameId3 { get; set; }

        // To load in the view 
        public List<Game> AvailableGames = new List<Game>();
    }
}
