using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BoardgameProject.Domain.Models
{
    public class GameNight
    {
        [Key]
        public int GameNightId { get; set; }
        public DateTime HostedOnDateTime { get; set; }
        public string Street { get; set; } = null!;
        public int HouseNumber { get; set; }
        public string City { get; set; } = null!;
        public int MaxPlayers { get; set; }
        public string AvailableFood { get; set; } = null!;
        public bool HasLactoseFreeFood { get; set; }
        public bool HasVeganFood { get; set; }
        public bool HasNutFreeFood { get; set; }
        public bool HasAlcoholDrinks { get; set; }
        public bool IsEighteenPlus { get; set; }

        public ICollection<GameNightEnrollement> Enrollments { get; set; } = new List<GameNightEnrollement>();

        // References
        public User Organiser { get; set; } = null!;
        public int OrganiserId { get; set; }
        
        public ICollection<Game> PlayedGames { get; set; } = new List<Game>();
        [InverseProperty("LeftOnGameNight")]
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
