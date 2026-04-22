using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig205 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo1DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo2DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaPublicacionDGAF",
                table: "LiquidacionesMensuales",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Anexo1DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo2DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "FechaPublicacionDGAF",
                table: "LiquidacionesMensuales");
        }
    }
}
