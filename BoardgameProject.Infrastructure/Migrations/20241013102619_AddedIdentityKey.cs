using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoardgameProject.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedIdentityKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IdentityKey",
                schema: "MainSchema",
                table: "Users",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Users_IdentityKey",
                schema: "MainSchema",
                table: "Users",
                column: "IdentityKey",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_IdentityKey",
                schema: "MainSchema",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IdentityKey",
                schema: "MainSchema",
                table: "Users");
        }
    }
}
