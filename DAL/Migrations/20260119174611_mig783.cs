using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig783 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Entidades_PorcentajeDisponible",
                table: "Entidades",
                column: "PorcentajeDisponible");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_GIT",
                table: "ConceptosHaberes",
                column: "GIT");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Entidades_PorcentajeDisponible",
                table: "Entidades");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_GIT",
                table: "ConceptosHaberes");
        }
    }
}
