using System.ComponentModel.DataAnnotations;

namespace BoardgameProject.Domain.Models
{
    public class Game
    {
        [Key]
        public int GameId { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Genre { get; set; } = null!;
        public bool IsEightteenPlus { get; set; }
        public string FotoUrl { get; set; } = null!;
        public string TypeOfGame { get; set; } = null!;

        // References
        public ICollection<GameNight> PlayedAt { get; set; } = new List<GameNight>();
    }
}
