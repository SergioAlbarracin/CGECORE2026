using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig309 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Autorizado",
                table: "PersonasConceptos",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "DocumentacionRespaldatoria",
                table: "PersonasConceptos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LiquidacionId",
                table: "PersonasConceptos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObservacionesRechazo",
                table: "PersonasConceptos",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Rechazado",
                table: "PersonasConceptos",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UsuarioAutorizadorId",
                table: "PersonasConceptos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ConceptoId",
                table: "Avisos",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ImporteDesde",
                table: "Avisos",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ImporteHasta",
                table: "Avisos",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "LiquidacionId",
                table: "Avisos",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "TodosConceptos",
                table: "Avisos",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_PersonasConceptos_LiquidacionId",
                table: "PersonasConceptos",
                column: "LiquidacionId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasConceptos_UsuarioAutorizadorId",
                table: "PersonasConceptos",
                column: "UsuarioAutorizadorId");

            migrationBuilder.CreateIndex(
                name: "IX_Avisos_ConceptoId",
                table: "Avisos",
                column: "ConceptoId");

            migrationBuilder.CreateIndex(
                name: "IX_Avisos_LiquidacionId",
                table: "Avisos",
                column: "LiquidacionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Avisos_ConceptosHaberes_ConceptoId",
                table: "Avisos",
                column: "ConceptoId",
                principalTable: "ConceptosHaberes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Avisos_LiquidacionesMensuales_LiquidacionId",
                table: "Avisos",
                column: "LiquidacionId",
                principalTable: "LiquidacionesMensuales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasConceptos_LiquidacionesMensuales_LiquidacionId",
                table: "PersonasConceptos",
                column: "LiquidacionId",
                principalTable: "LiquidacionesMensuales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasConceptos_Personas_UsuarioAutorizadorId",
                table: "PersonasConceptos",
                column: "UsuarioAutorizadorId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Avisos_ConceptosHaberes_ConceptoId",
                table: "Avisos");

            migrationBuilder.DropForeignKey(
                name: "FK_Avisos_LiquidacionesMensuales_LiquidacionId",
                table: "Avisos");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonasConceptos_LiquidacionesMensuales_LiquidacionId",
                table: "PersonasConceptos");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonasConceptos_Personas_UsuarioAutorizadorId",
                table: "PersonasConceptos");

            migrationBuilder.DropIndex(
                name: "IX_PersonasConceptos_LiquidacionId",
                table: "PersonasConceptos");

            migrationBuilder.DropIndex(
                name: "IX_PersonasConceptos_UsuarioAutorizadorId",
                table: "PersonasConceptos");

            migrationBuilder.DropIndex(
                name: "IX_Avisos_ConceptoId",
                table: "Avisos");

            migrationBuilder.DropIndex(
                name: "IX_Avisos_LiquidacionId",
                table: "Avisos");

            migrationBuilder.DropColumn(
                name: "Autorizado",
                table: "PersonasConceptos");

            migrationBuilder.DropColumn(
                name: "DocumentacionRespaldatoria",
                table: "PersonasConceptos");

            migrationBuilder.DropColumn(
                name: "LiquidacionId",
                table: "PersonasConceptos");

            migrationBuilder.DropColumn(
                name: "ObservacionesRechazo",
                table: "PersonasConceptos");

            migrationBuilder.DropColumn(
                name: "Rechazado",
                table: "PersonasConceptos");

            migrationBuilder.DropColumn(
                name: "UsuarioAutorizadorId",
                table: "PersonasConceptos");

            migrationBuilder.DropColumn(
                name: "ConceptoId",
                table: "Avisos");

            migrationBuilder.DropColumn(
                name: "ImporteDesde",
                table: "Avisos");

            migrationBuilder.DropColumn(
                name: "ImporteHasta",
                table: "Avisos");

            migrationBuilder.DropColumn(
                name: "LiquidacionId",
                table: "Avisos");

            migrationBuilder.DropColumn(
                name: "TodosConceptos",
                table: "Avisos");
        }
    }
}
