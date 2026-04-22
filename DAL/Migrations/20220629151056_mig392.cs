using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig392 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Adelanto",
                table: "TiposLiquidaciones",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "Bruto",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Descuentos",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Neto",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Adelanto",
                table: "TiposLiquidaciones");

            migrationBuilder.DropColumn(
                name: "Bruto",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "Descuentos",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "Neto",
                table: "LiquidacionesPersonas");
        }
    }
}
