using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig691 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_PersonasConceptos_Autorizado",
                table: "PersonasConceptos",
                column: "Autorizado");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasConceptos_FechaBaja",
                table: "PersonasConceptos",
                column: "FechaBaja");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasConceptos_Rechazado",
                table: "PersonasConceptos",
                column: "Rechazado");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PersonasConceptos_Autorizado",
                table: "PersonasConceptos");

            migrationBuilder.DropIndex(
                name: "IX_PersonasConceptos_FechaBaja",
                table: "PersonasConceptos");

            migrationBuilder.DropIndex(
                name: "IX_PersonasConceptos_Rechazado",
                table: "PersonasConceptos");
        }
    }
}
