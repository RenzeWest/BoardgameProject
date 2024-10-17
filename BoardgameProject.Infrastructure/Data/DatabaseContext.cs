using BoardgameProject.Domain.Enumerations;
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

            // Database seeding for the games, since the users can't create them them selfes.

            var games = new List<Game>()
            {
                new Game
                {
                    GameId = 1,
                    Name = "Schaak",
                    Description = "Schaken is een strategisch bordspel voor twee spelers, waarbij elk probeert de koning van de ander schaakmat te zetten. Het spelbord bestaat uit 64 velden in een patroon van 8x8, en beide spelers beginnen met zestien stukken: één koning, één koningin, twee torens, twee lopers, twee paarden en acht pionnen. Elk type stuk beweegt op een unieke manier. Het doel is om de koning van de tegenstander zodanig aan te vallen dat deze niet meer kan ontsnappen – dit heet schaakmat. Schaken vereist denkvermogen, planning en tactiek, en het spel eindigt wanneer een speler schaakmat wordt gezet, op tijd verliest, of remise wordt overeengekomen.",
                    Genre = Genre.Gezelschap,
                    IsEightteenPlus = false,
                    FotoUrl = "https://media.s-bol.com/YMDMomzQ4A62/550x337.jpg",
                    TypeOfGame = GameType.Denkspel
                },
                new Game
                {
                    GameId = 2,
                    Name = "Dammen",
                    Description = "Dammen is een bordspel voor twee spelers dat wordt gespeeld op een bord met 64 velden, afwisselend zwart en wit, waarbij alleen de zwarte velden worden gebruikt. Elke speler begint met twaalf schijven, die diagonaal over het bord bewegen. Het doel is om alle schijven van de tegenstander te slaan door eroverheen te springen naar een leeg veld direct erachter. Als een schijf de overkant van het bord bereikt, wordt deze gepromoveerd tot dam, wat extra bewegingsmogelijkheden biedt. Het spel vereist strategie en planning, en eindigt wanneer één speler geen zetten meer kan maken of al zijn schijven verliest.",
                    Genre = Genre.Gezelschap,
                    IsEightteenPlus = false,
                    FotoUrl = "https://media.s-bol.com/qDrRGlRg03or/4Q88N97/1200x783.jpg",
                    TypeOfGame = GameType.Denkspel
                    
                },
                new Game
                {
                    GameId = 3,
                    Name = "Cards agains humanity",
                    Description = "Cards Against Humanity is een kaartspel voor volwassenen dat draait om humor en creativiteit. Het spel bestaat uit zwarte en witte kaarten. Op elke zwarte kaart staat een vraag of een zin met een open plek, terwijl de witte kaarten uiteenlopende, vaak absurde of schokkende antwoorden bevatten. Spelers wisselen beurten af om de zwarte kaarten voor te lezen, en de andere spelers kiezen vervolgens de beste of grappigste witte kaart om de zin te voltooien. Het doel is simpel: wie de grappigste antwoorden geeft, wint. Het spel is bedoeld om grenzen op te zoeken en zorgt gegarandeerd voor veel gelach en verrassende momenten!",
                    Genre = Genre.Gezelschap,
                    IsEightteenPlus = true,
                    FotoUrl = "https://i.ebayimg.com/images/g/5M0AAOSwdzNdK7~U/s-l140.jpg",
                    TypeOfGame = GameType.Kaartspel


                },
                new Game
                {
                    GameId = 4,
                    Name = "Risk",
                    Description = "Risk is een strategisch bordspel waarin spelers proberen wereldheerschappij te bereiken door middel van militaire veroveringen. Elke speler bestuurt een leger en strijdt om territoria op de kaart, waarbij het doel is om alle gebieden te veroveren en de andere spelers te verslaan. Door middel van aanvallen, verdedigingen en het slim inzetten van versterkingen, proberen spelers hun invloed uit te breiden. Diplomatie en strategische allianties kunnen ook een rol spelen. Risk combineert strategie en geluk, wat zorgt voor spannende en onvoorspelbare spelavonden!",
                    Genre = Genre.Spanning,
                    IsEightteenPlus = false,
                    FotoUrl = "http://gamesver.com/wp-content/uploads/2020/06/Close-up-of-board-pieces-for-Risk-board-game-made-by-Hasbro.jpg",
                    TypeOfGame = GameType.Bordspel


                },
                new Game
                {
                    GameId = 5,
                    Name = "Escape Room: The Game",
                    Description = "Escape Room: The Game brengt de spanning van een echte escape room naar je huiskamer. In dit coöperatieve spel werken spelers samen om puzzels op te lossen, raadsels te ontrafelen en codes te kraken binnen een tijdslimiet van 60 minuten. Het spel bevat verschillende scenario’s, elk met een uniek thema, zoals een ontsnapping uit een gevangenis, het ontrafelen van een mysterie in een oud tempelcomplex, of het stoppen van een virusuitbraak. Spelers gebruiken de speciale Chrono Decoder om codes in te voeren, wat een extra spanningsfactor toevoegt. Door goed samen te werken, logisch na te denken en snel te handelen, proberen spelers te ontsnappen voordat de tijd op is.",
                    Genre = Genre.Samenwerken,
                    IsEightteenPlus = false,
                    FotoUrl = "https://m.media-amazon.com/images/I/91SVPNVs-kL._AC_SX679_.jpg",
                    TypeOfGame = GameType.Denkspel


                },
                new Game
                {
                    GameId = 6,
                    Name = "7 Wonders Duel",
                    Description = "7 Wonders Duel is een strategisch kaartspel voor twee spelers waarin je een beschaving opbouwt en strijdt om de overwinning via militaire, wetenschappelijke of puntenscore routes. Door kaarten te kiezen in drie tijdperken, verzamel je grondstoffen, bouw je wonderen, en versterk je jouw stad. Het spel vereist slimme keuzes en strategie, wat elk potje uniek maakt.",
                    Genre = Genre.Spanning,
                    IsEightteenPlus = false,
                    FotoUrl = "https://www.ludifolie.com/13233-large_default/7-wonders-duel.jpg",
                    TypeOfGame = GameType.Bordspel


                },
                new Game
                {
                    GameId = 7,
                    Name = "Poker",
                    Description = "Poker is een kaartspel waarbij spelers inzetten op de waarde van hun hand, met als doel de hoogste combinatie te hebben of andere spelers te laten passen. Het spel kent verschillende varianten, zoals Texas Hold’em en Omaha, maar de kern draait altijd om strategisch inzetten, bluffen en het lezen van tegenstanders. Spelers winnen door de beste hand te tonen of door als laatste in het spel te blijven wanneer anderen hun inzet niet kunnen of willen verhogen.",
                    Genre = Genre.Spanning,
                    IsEightteenPlus = true,
                    FotoUrl = "https://cdn.britannica.com/73/244173-050-13235B84/Royal-Flush-poker-card-game-gambling.jpg?w=600&q=60",
                    TypeOfGame = GameType.Kaartspel


                }
            };

            modelBuilder.Entity<Game>().HasData(games);

        }
    }
}
