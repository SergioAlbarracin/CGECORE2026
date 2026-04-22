using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig310 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ObservacionesRechazoAlta",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Rechazado",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "RechazadoPorId",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonasSeguros_RechazadoPorId",
                table: "PersonasSeguros",
                column: "RechazadoPorId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasSeguros_Personas_RechazadoPorId",
                table: "PersonasSeguros",
                column: "RechazadoPorId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasSeguros_Personas_RechazadoPorId",
                table: "PersonasSeguros");

            migrationBuilder.DropIndex(
                name: "IX_PersonasSeguros_RechazadoPorId",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "ObservacionesRechazoAlta",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "Rechazado",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "RechazadoPorId",
                table: "PersonasSeguros");
        }
    }
}
