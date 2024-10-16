using BoardgameProject.Domain.Enumerations;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace BoardgameProject.Domain.Models
{
    [Index(nameof(Name), IsUnique = true)]
    public class Game
    {
        [Key]
        public int GameId { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public Genre Genre { get; set; }
        public bool IsEightteenPlus { get; set; }
        public string FotoUrl { get; set; } = null!;
        public GameType TypeOfGame { get; set; }

        // References
        public ICollection<GameNight> PlayedAt { get; set; } = new List<GameNight>();
    }
}
