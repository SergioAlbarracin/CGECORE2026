using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig578 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NumeroSidifAportesPersonalesIOSFA",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroSidifCargosVariosIOSFA",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroSidifContribucionesPatronalesIOSFA",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VencimientoOPIOSFA",
                table: "LiquidacionesMensuales",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NumeroSidifAportesPersonalesIOSFA",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "NumeroSidifCargosVariosIOSFA",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "NumeroSidifContribucionesPatronalesIOSFA",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "VencimientoOPIOSFA",
                table: "LiquidacionesMensuales");
        }
    }
}
