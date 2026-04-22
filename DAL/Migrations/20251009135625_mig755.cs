using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig755 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "QuiebraDesde",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "QuiebraHasta",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personas_QuiebraDesde",
                table: "Personas",
                column: "QuiebraDesde");

            migrationBuilder.CreateIndex(
                name: "IX_Personas_QuiebraHasta",
                table: "Personas",
                column: "QuiebraHasta");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Personas_QuiebraDesde",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_QuiebraHasta",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "QuiebraDesde",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "QuiebraHasta",
                table: "Personas");
        }
    }
}
