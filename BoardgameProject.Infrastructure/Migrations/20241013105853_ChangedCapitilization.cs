using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoardgameProject.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangedCapitilization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "gender",
                schema: "MainSchema",
                table: "Users",
                newName: "Gender");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Gender",
                schema: "MainSchema",
                table: "Users",
                newName: "gender");
        }
    }
}
