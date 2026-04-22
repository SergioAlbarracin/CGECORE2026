using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig601 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "MinimoGananciasCasado",
                table: "LiquidacionesMensuales",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MinimoGananciasSoltero",
                table: "LiquidacionesMensuales",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MinimoGananciasCasado",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "MinimoGananciasSoltero",
                table: "LiquidacionesMensuales");
        }
    }
}
