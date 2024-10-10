using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BoardgameProject.Domain.Models
{
    public class Review
    {
        [Key]
        public int ReviewId { get; set; }
        public string ReviewText { get; set; } = null!; 
        public int RatingScore { get; set; }

        // References
        public GameNight LeftOnGameNight { get; set; } = null!;
        public int GameNightId { get; set; }
        public User LeftOnUser { get; set; } = null!;
        public int LeftOnUserId { get; set; }
        public User WritenBy { get; set; } = null!;
        public int WritenById { get; set; }

    }
}
