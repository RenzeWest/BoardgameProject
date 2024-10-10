using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BoardgameProject.Domain.Models
{
    public class GameNightEnrollement
    {

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int GameNightId { get; set; }
        public GameNight GameNight { get; set; } = null!;

    }
}
