using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig378 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HorasDocente",
                table: "LiquidacionesPersonas");

            migrationBuilder.AddColumn<bool>(
                name: "CargoDocente",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CargoDocente",
                table: "LiquidacionesPersonas");

            migrationBuilder.AddColumn<int>(
                name: "HorasDocente",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0);
        }
    }
}
