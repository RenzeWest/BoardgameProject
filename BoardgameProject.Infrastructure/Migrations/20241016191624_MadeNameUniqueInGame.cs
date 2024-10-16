using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoardgameProject.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MadeNameUniqueInGame : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "MainSchema",
                table: "Games",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Games_Name",
                schema: "MainSchema",
                table: "Games",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Games_Name",
                schema: "MainSchema",
                table: "Games");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "MainSchema",
                table: "Games",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
