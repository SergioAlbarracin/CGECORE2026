using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig293 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Adhesion",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "AltaBeneficiario",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ProcesadaBaja",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ProcesadaBajaPersonaId",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonasSeguros_ProcesadaBajaPersonaId",
                table: "PersonasSeguros",
                column: "ProcesadaBajaPersonaId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasSeguros_Personas_ProcesadaBajaPersonaId",
                table: "PersonasSeguros",
                column: "ProcesadaBajaPersonaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasSeguros_Personas_ProcesadaBajaPersonaId",
                table: "PersonasSeguros");

            migrationBuilder.DropIndex(
                name: "IX_PersonasSeguros_ProcesadaBajaPersonaId",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "Adhesion",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "AltaBeneficiario",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "ProcesadaBaja",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "ProcesadaBajaPersonaId",
                table: "PersonasSeguros");
        }
    }
}
