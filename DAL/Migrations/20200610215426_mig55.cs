using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig55 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "MenuAdministrador",
                table: "Perfiles",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "MenuEntidades",
                table: "Perfiles",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "MenuPersona",
                table: "Perfiles",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "MenuULH",
                table: "Perfiles",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MenuAdministrador",
                table: "Perfiles");

            migrationBuilder.DropColumn(
                name: "MenuEntidades",
                table: "Perfiles");

            migrationBuilder.DropColumn(
                name: "MenuPersona",
                table: "Perfiles");

            migrationBuilder.DropColumn(
                name: "MenuULH",
                table: "Perfiles");
        }
    }
}
