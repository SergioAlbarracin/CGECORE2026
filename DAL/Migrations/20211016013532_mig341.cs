using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig341 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "CargadoPersonaId",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonasSeguros_CargadoPersonaId",
                table: "PersonasSeguros",
                column: "CargadoPersonaId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasSeguros_Personas_CargadoPersonaId",
                table: "PersonasSeguros",
                column: "CargadoPersonaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasSeguros_Personas_CargadoPersonaId",
                table: "PersonasSeguros");

            migrationBuilder.DropIndex(
                name: "IX_PersonasSeguros_CargadoPersonaId",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "CargadoPersonaId",
                table: "PersonasSeguros");
        }
    }
}
