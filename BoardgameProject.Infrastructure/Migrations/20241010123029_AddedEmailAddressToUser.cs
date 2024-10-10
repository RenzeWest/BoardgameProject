using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoardgameProject.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedEmailAddressToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EmailAddress",
                schema: "MainSchema",
                table: "Users",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Users_EmailAddress",
                schema: "MainSchema",
                table: "Users",
                column: "EmailAddress",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_EmailAddress",
                schema: "MainSchema",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "EmailAddress",
                schema: "MainSchema",
                table: "Users");
        }
    }
}
