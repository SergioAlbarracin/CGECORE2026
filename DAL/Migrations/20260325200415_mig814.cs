using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig814 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "LiquidaDescuentos",
                table: "LiquidacionesMensuales",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LiquidaEmbargos",
                table: "LiquidacionesMensuales",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Liquidaganancias",
                table: "LiquidacionesMensuales",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LiquidaDescuentos",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "LiquidaEmbargos",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Liquidaganancias",
                table: "LiquidacionesMensuales");
        }
    }
}
