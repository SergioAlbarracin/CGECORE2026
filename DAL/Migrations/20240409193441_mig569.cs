using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig569 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCarga",
                table: "LiquidacionesVarias",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEventos_Aprobado",
                table: "PersonasEventos",
                column: "Aprobado");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEventos_FechaBaja",
                table: "PersonasEventos",
                column: "FechaBaja");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEventos_Rechazado",
                table: "PersonasEventos",
                column: "Rechazado");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PersonasEventos_Aprobado",
                table: "PersonasEventos");

            migrationBuilder.DropIndex(
                name: "IX_PersonasEventos_FechaBaja",
                table: "PersonasEventos");

            migrationBuilder.DropIndex(
                name: "IX_PersonasEventos_Rechazado",
                table: "PersonasEventos");

            migrationBuilder.DropColumn(
                name: "FechaCarga",
                table: "LiquidacionesVarias");
        }
    }
}
