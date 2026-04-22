using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig407 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasVersiones_PersonasEventos_EventoId",
                table: "PersonasVersiones");

            migrationBuilder.DropIndex(
                name: "IX_PersonasVersiones_EventoId",
                table: "PersonasVersiones");

            migrationBuilder.DropColumn(
                name: "EventoId",
                table: "PersonasVersiones");

            migrationBuilder.AddColumn<long>(
                name: "PersonaId",
                table: "PersonasVersiones",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ConceptoAnteriorId",
                table: "PersonasEventos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ConceptoNuevoId",
                table: "PersonasEventos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FamiliarAnteriorId",
                table: "PersonasEventos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FamiliarNuevoId",
                table: "PersonasEventos",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "PersonaAnteriorId",
                table: "PersonasEventos",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "PersonaNuevoId",
                table: "PersonasEventos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonasVersiones_PersonaId",
                table: "PersonasVersiones",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEventos_ConceptoAnteriorId",
                table: "PersonasEventos",
                column: "ConceptoAnteriorId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEventos_ConceptoNuevoId",
                table: "PersonasEventos",
                column: "ConceptoNuevoId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEventos_FamiliarAnteriorId",
                table: "PersonasEventos",
                column: "FamiliarAnteriorId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEventos_FamiliarNuevoId",
                table: "PersonasEventos",
                column: "FamiliarNuevoId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEventos_PersonaAnteriorId",
                table: "PersonasEventos",
                column: "PersonaAnteriorId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEventos_PersonaNuevoId",
                table: "PersonasEventos",
                column: "PersonaNuevoId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasEventos_PersonasConceptos_ConceptoAnteriorId",
                table: "PersonasEventos",
                column: "ConceptoAnteriorId",
                principalTable: "PersonasConceptos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasEventos_PersonasConceptos_ConceptoNuevoId",
                table: "PersonasEventos",
                column: "ConceptoNuevoId",
                principalTable: "PersonasConceptos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasEventos_Familiares_FamiliarAnteriorId",
                table: "PersonasEventos",
                column: "FamiliarAnteriorId",
                principalTable: "Familiares",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasEventos_Familiares_FamiliarNuevoId",
                table: "PersonasEventos",
                column: "FamiliarNuevoId",
                principalTable: "Familiares",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasEventos_PersonasVersiones_PersonaAnteriorId",
                table: "PersonasEventos",
                column: "PersonaAnteriorId",
                principalTable: "PersonasVersiones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasEventos_PersonasVersiones_PersonaNuevoId",
                table: "PersonasEventos",
                column: "PersonaNuevoId",
                principalTable: "PersonasVersiones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasVersiones_Personas_PersonaId",
                table: "PersonasVersiones",
                column: "PersonaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasEventos_PersonasConceptos_ConceptoAnteriorId",
                table: "PersonasEventos");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonasEventos_PersonasConceptos_ConceptoNuevoId",
                table: "PersonasEventos");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonasEventos_Familiares_FamiliarAnteriorId",
                table: "PersonasEventos");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonasEventos_Familiares_FamiliarNuevoId",
                table: "PersonasEventos");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonasEventos_PersonasVersiones_PersonaAnteriorId",
                table: "PersonasEventos");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonasEventos_PersonasVersiones_PersonaNuevoId",
                table: "PersonasEventos");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonasVersiones_Personas_PersonaId",
                table: "PersonasVersiones");

            migrationBuilder.DropIndex(
                name: "IX_PersonasVersiones_PersonaId",
                table: "PersonasVersiones");

            migrationBuilder.DropIndex(
                name: "IX_PersonasEventos_ConceptoAnteriorId",
                table: "PersonasEventos");

            migrationBuilder.DropIndex(
                name: "IX_PersonasEventos_ConceptoNuevoId",
                table: "PersonasEventos");

            migrationBuilder.DropIndex(
                name: "IX_PersonasEventos_FamiliarAnteriorId",
                table: "PersonasEventos");

            migrationBuilder.DropIndex(
                name: "IX_PersonasEventos_FamiliarNuevoId",
                table: "PersonasEventos");

            migrationBuilder.DropIndex(
                name: "IX_PersonasEventos_PersonaAnteriorId",
                table: "PersonasEventos");

            migrationBuilder.DropIndex(
                name: "IX_PersonasEventos_PersonaNuevoId",
                table: "PersonasEventos");

            migrationBuilder.DropColumn(
                name: "PersonaId",
                table: "PersonasVersiones");

            migrationBuilder.DropColumn(
                name: "ConceptoAnteriorId",
                table: "PersonasEventos");

            migrationBuilder.DropColumn(
                name: "ConceptoNuevoId",
                table: "PersonasEventos");

            migrationBuilder.DropColumn(
                name: "FamiliarAnteriorId",
                table: "PersonasEventos");

            migrationBuilder.DropColumn(
                name: "FamiliarNuevoId",
                table: "PersonasEventos");

            migrationBuilder.DropColumn(
                name: "PersonaAnteriorId",
                table: "PersonasEventos");

            migrationBuilder.DropColumn(
                name: "PersonaNuevoId",
                table: "PersonasEventos");

            migrationBuilder.AddColumn<int>(
                name: "EventoId",
                table: "PersonasVersiones",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonasVersiones_EventoId",
                table: "PersonasVersiones",
                column: "EventoId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasVersiones_PersonasEventos_EventoId",
                table: "PersonasVersiones",
                column: "EventoId",
                principalTable: "PersonasEventos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
