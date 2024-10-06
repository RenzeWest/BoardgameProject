using System.ComponentModel.DataAnnotations;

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
        public bool IsEighteenPlus { get; set; }

        // References
        public User Organiser { get; set; } = null!;
        public int OrganiserId { get; set; }
        public ICollection<User> Enrollments { get; set; } = new List<User>();
        public ICollection<Game> PlayedGames { get; set; } = new List<Game>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
