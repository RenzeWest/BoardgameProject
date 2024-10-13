using BoardgameProject.Domain.Enumerations;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BoardgameProject.Domain.Models
{
    [Index(nameof(EmailAddress), IsUnique = true)]
    [Index(nameof(IdentityKey), IsUnique = true)]
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string IdentityKey { get; set; } = null!;
        public string EmailAddress { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public Gender Gender { get; set; }
        public string Street { get; set; } = null!;
        public int HouseNumber { get; set; }
        public string City { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        public bool IsLactoseFree { get; set; }
        public bool IsVegan { get; set; }
        public bool IsNutFree { get; set; }
        public bool IsAlcoholFree { get; set; }

        // References
        public ICollection<GameNightEnrollement> Enrollments { get; set; } = new List<GameNightEnrollement>();
        public ICollection<GameNight> OrganisedGameNights { get; set; } = new List<GameNight>();
        [InverseProperty("LeftOnUser")]
        public ICollection<Review> RecievedReviews { get; set; } = new List<Review>();
        [InverseProperty("WritenBy")]
        public ICollection<Review> WritenReviews { get; set; } = new List<Review>();

    }
}
