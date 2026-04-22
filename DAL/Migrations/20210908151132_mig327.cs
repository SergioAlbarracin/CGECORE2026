using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig327 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Anulada",
                table: "ViaticosCabecera",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "AnuladaPorId",
                table: "ViaticosCabecera",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RechazadoBaja",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RechazadoModifica",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "RechazadoPorBajaId",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "RechazadoPorModificaId",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ViaticosCabecera_AnuladaPorId",
                table: "ViaticosCabecera",
                column: "AnuladaPorId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasSeguros_RechazadoPorBajaId",
                table: "PersonasSeguros",
                column: "RechazadoPorBajaId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasSeguros_RechazadoPorModificaId",
                table: "PersonasSeguros",
                column: "RechazadoPorModificaId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasSeguros_Personas_RechazadoPorBajaId",
                table: "PersonasSeguros",
                column: "RechazadoPorBajaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasSeguros_Personas_RechazadoPorModificaId",
                table: "PersonasSeguros",
                column: "RechazadoPorModificaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ViaticosCabecera_Personas_AnuladaPorId",
                table: "ViaticosCabecera",
                column: "AnuladaPorId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasSeguros_Personas_RechazadoPorBajaId",
                table: "PersonasSeguros");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonasSeguros_Personas_RechazadoPorModificaId",
                table: "PersonasSeguros");

            migrationBuilder.DropForeignKey(
                name: "FK_ViaticosCabecera_Personas_AnuladaPorId",
                table: "ViaticosCabecera");

            migrationBuilder.DropIndex(
                name: "IX_ViaticosCabecera_AnuladaPorId",
                table: "ViaticosCabecera");

            migrationBuilder.DropIndex(
                name: "IX_PersonasSeguros_RechazadoPorBajaId",
                table: "PersonasSeguros");

            migrationBuilder.DropIndex(
                name: "IX_PersonasSeguros_RechazadoPorModificaId",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "Anulada",
                table: "ViaticosCabecera");

            migrationBuilder.DropColumn(
                name: "AnuladaPorId",
                table: "ViaticosCabecera");

            migrationBuilder.DropColumn(
                name: "RechazadoBaja",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "RechazadoModifica",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "RechazadoPorBajaId",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "RechazadoPorModificaId",
                table: "PersonasSeguros");
        }
    }
}
