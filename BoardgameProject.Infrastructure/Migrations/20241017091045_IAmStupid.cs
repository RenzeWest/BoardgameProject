using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BoardgameProject.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class IAmStupid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "MainSchema",
                table: "Games",
                columns: new[] { "GameId", "Description", "FotoUrl", "Genre", "IsEightteenPlus", "Name", "TypeOfGame" },
                values: new object[,]
                {
                    { 1, "Schaken is een strategisch bordspel voor twee spelers, waarbij elk probeert de koning van de ander schaakmat te zetten. Het spelbord bestaat uit 64 velden in een patroon van 8x8, en beide spelers beginnen met zestien stukken: één koning, één koningin, twee torens, twee lopers, twee paarden en acht pionnen. Elk type stuk beweegt op een unieke manier. Het doel is om de koning van de tegenstander zodanig aan te vallen dat deze niet meer kan ontsnappen – dit heet schaakmat. Schaken vereist denkvermogen, planning en tactiek, en het spel eindigt wanneer een speler schaakmat wordt gezet, op tijd verliest, of remise wordt overeengekomen.", "https://media.s-bol.com/YMDMomzQ4A62/550x337.jpg", 1, false, "Schaak", 3 },
                    { 2, "Dammen is een bordspel voor twee spelers dat wordt gespeeld op een bord met 64 velden, afwisselend zwart en wit, waarbij alleen de zwarte velden worden gebruikt. Elke speler begint met twaalf schijven, die diagonaal over het bord bewegen. Het doel is om alle schijven van de tegenstander te slaan door eroverheen te springen naar een leeg veld direct erachter. Als een schijf de overkant van het bord bereikt, wordt deze gepromoveerd tot dam, wat extra bewegingsmogelijkheden biedt. Het spel vereist strategie en planning, en eindigt wanneer één speler geen zetten meer kan maken of al zijn schijven verliest.", "https://media.s-bol.com/qDrRGlRg03or/4Q88N97/1200x783.jpg", 1, false, "Dammen", 3 },
                    { 3, "Cards Against Humanity is een kaartspel voor volwassenen dat draait om humor en creativiteit. Het spel bestaat uit zwarte en witte kaarten. Op elke zwarte kaart staat een vraag of een zin met een open plek, terwijl de witte kaarten uiteenlopende, vaak absurde of schokkende antwoorden bevatten. Spelers wisselen beurten af om de zwarte kaarten voor te lezen, en de andere spelers kiezen vervolgens de beste of grappigste witte kaart om de zin te voltooien. Het doel is simpel: wie de grappigste antwoorden geeft, wint. Het spel is bedoeld om grenzen op te zoeken en zorgt gegarandeerd voor veel gelach en verrassende momenten!", "https://i.ebayimg.com/images/g/5M0AAOSwdzNdK7~U/s-l140.jpg", 1, true, "Cards agains humanity", 0 },
                    { 4, "Risk is een strategisch bordspel waarin spelers proberen wereldheerschappij te bereiken door middel van militaire veroveringen. Elke speler bestuurt een leger en strijdt om territoria op de kaart, waarbij het doel is om alle gebieden te veroveren en de andere spelers te verslaan. Door middel van aanvallen, verdedigingen en het slim inzetten van versterkingen, proberen spelers hun invloed uit te breiden. Diplomatie en strategische allianties kunnen ook een rol spelen. Risk combineert strategie en geluk, wat zorgt voor spannende en onvoorspelbare spelavonden!", "http://gamesver.com/wp-content/uploads/2020/06/Close-up-of-board-pieces-for-Risk-board-game-made-by-Hasbro.jpg", 0, false, "Risk", 1 },
                    { 5, "Escape Room: The Game brengt de spanning van een echte escape room naar je huiskamer. In dit coöperatieve spel werken spelers samen om puzzels op te lossen, raadsels te ontrafelen en codes te kraken binnen een tijdslimiet van 60 minuten. Het spel bevat verschillende scenario’s, elk met een uniek thema, zoals een ontsnapping uit een gevangenis, het ontrafelen van een mysterie in een oud tempelcomplex, of het stoppen van een virusuitbraak. Spelers gebruiken de speciale Chrono Decoder om codes in te voeren, wat een extra spanningsfactor toevoegt. Door goed samen te werken, logisch na te denken en snel te handelen, proberen spelers te ontsnappen voordat de tijd op is.", "https://m.media-amazon.com/images/I/91SVPNVs-kL._AC_SX679_.jpg", 2, false, "Escape Room: The Game", 3 },
                    { 6, "7 Wonders Duel is een strategisch kaartspel voor twee spelers waarin je een beschaving opbouwt en strijdt om de overwinning via militaire, wetenschappelijke of puntenscore routes. Door kaarten te kiezen in drie tijdperken, verzamel je grondstoffen, bouw je wonderen, en versterk je jouw stad. Het spel vereist slimme keuzes en strategie, wat elk potje uniek maakt.", "https://www.ludifolie.com/13233-large_default/7-wonders-duel.jpg", 0, false, "7 Wonders Duel", 1 },
                    { 7, "Poker is een kaartspel waarbij spelers inzetten op de waarde van hun hand, met als doel de hoogste combinatie te hebben of andere spelers te laten passen. Het spel kent verschillende varianten, zoals Texas Hold’em en Omaha, maar de kern draait altijd om strategisch inzetten, bluffen en het lezen van tegenstanders. Spelers winnen door de beste hand te tonen of door als laatste in het spel te blijven wanneer anderen hun inzet niet kunnen of willen verhogen.", "https://cdn.britannica.com/73/244173-050-13235B84/Royal-Flush-poker-card-game-gambling.jpg?w=600&q=60", 0, true, "Poker", 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "MainSchema",
                table: "Games",
                keyColumn: "GameId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "MainSchema",
                table: "Games",
                keyColumn: "GameId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "MainSchema",
                table: "Games",
                keyColumn: "GameId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "MainSchema",
                table: "Games",
                keyColumn: "GameId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "MainSchema",
                table: "Games",
                keyColumn: "GameId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                schema: "MainSchema",
                table: "Games",
                keyColumn: "GameId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "MainSchema",
                table: "Games",
                keyColumn: "GameId",
                keyValue: 7);
        }
    }
}
