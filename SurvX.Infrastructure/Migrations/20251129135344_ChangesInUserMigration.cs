using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SurvX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangesInUserMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AccessibilityNeeds",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsVulnerable",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ProfileGroup",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccessibilityNeeds",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "IsVulnerable",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "ProfileGroup",
                table: "AspNetUsers");
        }
    }
}
