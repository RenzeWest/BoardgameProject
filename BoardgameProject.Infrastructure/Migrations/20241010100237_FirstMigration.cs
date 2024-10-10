using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoardgameProject.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FirstMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "MainSchema");

            migrationBuilder.CreateTable(
                name: "Games",
                schema: "MainSchema",
                columns: table => new
                {
                    GameId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Genre = table.Column<int>(type: "int", nullable: false),
                    IsEightteenPlus = table.Column<bool>(type: "bit", nullable: false),
                    FotoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TypeOfGame = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Games", x => x.GameId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                schema: "MainSchema",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    gender = table.Column<int>(type: "int", nullable: false),
                    Street = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HouseNumber = table.Column<int>(type: "int", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsLactoseFree = table.Column<bool>(type: "bit", nullable: false),
                    IsVegan = table.Column<bool>(type: "bit", nullable: false),
                    IsNutFree = table.Column<bool>(type: "bit", nullable: false),
                    IsAlcoholFree = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "GameNights",
                schema: "MainSchema",
                columns: table => new
                {
                    GameNightId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HostedOnDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Street = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HouseNumber = table.Column<int>(type: "int", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaxPlayers = table.Column<int>(type: "int", nullable: false),
                    AvailableFood = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HasLactoseFreeFood = table.Column<bool>(type: "bit", nullable: false),
                    HasVeganFood = table.Column<bool>(type: "bit", nullable: false),
                    HasNutFreeFood = table.Column<bool>(type: "bit", nullable: false),
                    HasAlcoholDrinks = table.Column<bool>(type: "bit", nullable: false),
                    IsEighteenPlus = table.Column<bool>(type: "bit", nullable: false),
                    OrganiserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameNights", x => x.GameNightId);
                    table.ForeignKey(
                        name: "FK_GameNights_Users_OrganiserId",
                        column: x => x.OrganiserId,
                        principalSchema: "MainSchema",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GameGameNight",
                schema: "MainSchema",
                columns: table => new
                {
                    PlayedAtGameNightId = table.Column<int>(type: "int", nullable: false),
                    PlayedGamesGameId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameGameNight", x => new { x.PlayedAtGameNightId, x.PlayedGamesGameId });
                    table.ForeignKey(
                        name: "FK_GameGameNight_GameNights_PlayedAtGameNightId",
                        column: x => x.PlayedAtGameNightId,
                        principalSchema: "MainSchema",
                        principalTable: "GameNights",
                        principalColumn: "GameNightId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GameGameNight_Games_PlayedGamesGameId",
                        column: x => x.PlayedGamesGameId,
                        principalSchema: "MainSchema",
                        principalTable: "Games",
                        principalColumn: "GameId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GameNightEnrollements",
                schema: "MainSchema",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    GameNightId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameNightEnrollements", x => new { x.UserId, x.GameNightId });
                    table.ForeignKey(
                        name: "FK_GameNightEnrollements_GameNights_GameNightId",
                        column: x => x.GameNightId,
                        principalSchema: "MainSchema",
                        principalTable: "GameNights",
                        principalColumn: "GameNightId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GameNightEnrollements_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "MainSchema",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                schema: "MainSchema",
                columns: table => new
                {
                    ReviewId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReviewText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RatingScore = table.Column<int>(type: "int", nullable: false),
                    GameNightId = table.Column<int>(type: "int", nullable: false),
                    LeftOnUserId = table.Column<int>(type: "int", nullable: false),
                    WritenById = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.ReviewId);
                    table.ForeignKey(
                        name: "FK_Reviews_GameNights_GameNightId",
                        column: x => x.GameNightId,
                        principalSchema: "MainSchema",
                        principalTable: "GameNights",
                        principalColumn: "GameNightId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_LeftOnUserId",
                        column: x => x.LeftOnUserId,
                        principalSchema: "MainSchema",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_WritenById",
                        column: x => x.WritenById,
                        principalSchema: "MainSchema",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GameGameNight_PlayedGamesGameId",
                schema: "MainSchema",
                table: "GameGameNight",
                column: "PlayedGamesGameId");

            migrationBuilder.CreateIndex(
                name: "IX_GameNightEnrollements_GameNightId",
                schema: "MainSchema",
                table: "GameNightEnrollements",
                column: "GameNightId");

            migrationBuilder.CreateIndex(
                name: "IX_GameNights_OrganiserId",
                schema: "MainSchema",
                table: "GameNights",
                column: "OrganiserId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_GameNightId",
                schema: "MainSchema",
                table: "Reviews",
                column: "GameNightId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_LeftOnUserId",
                schema: "MainSchema",
                table: "Reviews",
                column: "LeftOnUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_WritenById",
                schema: "MainSchema",
                table: "Reviews",
                column: "WritenById");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GameGameNight",
                schema: "MainSchema");

            migrationBuilder.DropTable(
                name: "GameNightEnrollements",
                schema: "MainSchema");

            migrationBuilder.DropTable(
                name: "Reviews",
                schema: "MainSchema");

            migrationBuilder.DropTable(
                name: "Games",
                schema: "MainSchema");

            migrationBuilder.DropTable(
                name: "GameNights",
                schema: "MainSchema");

            migrationBuilder.DropTable(
                name: "Users",
                schema: "MainSchema");
        }
    }
}
