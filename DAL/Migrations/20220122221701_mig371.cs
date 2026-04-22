using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig371 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "BBMM",
                table: "Entidades",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Casino",
                table: "Entidades",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Dto1412",
                table: "Entidades",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BBMM",
                table: "Entidades");

            migrationBuilder.DropColumn(
                name: "Casino",
                table: "Entidades");

            migrationBuilder.DropColumn(
                name: "Dto1412",
                table: "Entidades");
        }
    }
}
