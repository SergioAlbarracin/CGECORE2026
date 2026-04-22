using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig447 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DescuentosLey",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "HorasExtras",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "IncrementoSalarial",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "NoRemunerativo",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "RemuneracionTotal",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Remunerativo",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SAC",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ZonaDesfavorable",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DescuentosLey",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "HorasExtras",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "IncrementoSalarial",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "NoRemunerativo",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "RemuneracionTotal",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "Remunerativo",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "SAC",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "ZonaDesfavorable",
                table: "LiquidacionesPersonas");
        }
    }
}
