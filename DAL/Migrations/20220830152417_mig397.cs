using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig397 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaUltimoAscenso",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeLiquidacion",
                table: "Personas",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaUltimoAscenso",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "PorcentajeLiquidacion",
                table: "Personas");
        }
    }
}
