using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig787 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_Debe",
                table: "ConceptosHaberes",
                column: "Debe");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_Exterior",
                table: "ConceptosHaberes",
                column: "Exterior");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_Haber",
                table: "ConceptosHaberes",
                column: "Haber");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_TransitoriosExterior",
                table: "ConceptosHaberes",
                column: "TransitoriosExterior");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_Debe",
                table: "ConceptosHaberes");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_Exterior",
                table: "ConceptosHaberes");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_Haber",
                table: "ConceptosHaberes");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_TransitoriosExterior",
                table: "ConceptosHaberes");
        }
    }
}
