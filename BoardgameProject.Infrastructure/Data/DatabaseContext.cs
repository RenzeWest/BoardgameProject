using BoardgameProject.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace BoardgameProject.Infrastructure
{
    public class DatabaseContext : DbContext
    {

        public DbSet<User> Users { get; set; }
        public DbSet<GameNight> GameNights { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<GameNightEnrollement> GameNightEnrollements { get; set; }

        public const string SQL_SCHEMA = "MainSchema";
            
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema(SQL_SCHEMA);

            // GameNightEnrollement
            modelBuilder.Entity<GameNightEnrollement>().HasKey(gne => new
            {
                gne.UserId,
                gne.GameNightId
            });

            modelBuilder.Entity<GameNightEnrollement>()
                .HasOne(gne => gne.User)
                .WithMany(u => u.Enrollments)
                .HasForeignKey(gne => gne.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<GameNightEnrollement>()
                .HasOne(gne => gne.GameNight)
                .WithMany(gn => gn.Enrollments)
                .HasForeignKey(gne => gne.GameNightId)
                .OnDelete(DeleteBehavior.Restrict);

            // Review
            modelBuilder.Entity<Review>()
                .HasOne(r => r.LeftOnUser)
                .WithMany(lou => lou.RecievedReviews)
                .HasForeignKey(r => r.LeftOnUserId) 
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.WritenBy)
                .WithMany(wb => wb.WritenReviews)
                .HasForeignKey(r => r.WritenById)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
