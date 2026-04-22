using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig729 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_DescuentoLey",
                table: "ConceptosHaberes",
                column: "DescuentoLey");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_Prioridad",
                table: "ConceptosHaberes",
                column: "Prioridad");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_DescuentoLey",
                table: "ConceptosHaberes");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_Prioridad",
                table: "ConceptosHaberes");
        }
    }
}
