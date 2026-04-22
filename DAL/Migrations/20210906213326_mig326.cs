using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig326 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AmparoFamiliarModifica",
                table: "PersonasSeguros",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ConyugeModifica",
                table: "PersonasSeguros",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "CuotaInicialModifica",
                table: "PersonasSeguros",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "Modifica",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "ModificaBeneficiario",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObservacionesModifica",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PrimaInicialModifica",
                table: "PersonasSeguros",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<long>(
                name: "ProcesadaModificaPersonaId",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ProcesadaModificada",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TipoSeguroModificaId",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonasSeguros_ProcesadaModificaPersonaId",
                table: "PersonasSeguros",
                column: "ProcesadaModificaPersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasSeguros_TipoSeguroModificaId",
                table: "PersonasSeguros",
                column: "TipoSeguroModificaId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasSeguros_Personas_ProcesadaModificaPersonaId",
                table: "PersonasSeguros",
                column: "ProcesadaModificaPersonaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasSeguros_TiposSegurosRenglones_TipoSeguroModificaId",
                table: "PersonasSeguros",
                column: "TipoSeguroModificaId",
                principalTable: "TiposSegurosRenglones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasSeguros_Personas_ProcesadaModificaPersonaId",
                table: "PersonasSeguros");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonasSeguros_TiposSegurosRenglones_TipoSeguroModificaId",
                table: "PersonasSeguros");

            migrationBuilder.DropIndex(
                name: "IX_PersonasSeguros_ProcesadaModificaPersonaId",
                table: "PersonasSeguros");

            migrationBuilder.DropIndex(
                name: "IX_PersonasSeguros_TipoSeguroModificaId",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "AmparoFamiliarModifica",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "ConyugeModifica",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "CuotaInicialModifica",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "Modifica",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "ModificaBeneficiario",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "ObservacionesModifica",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "PrimaInicialModifica",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "ProcesadaModificaPersonaId",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "ProcesadaModificada",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "TipoSeguroModificaId",
                table: "PersonasSeguros");
        }
    }
}
