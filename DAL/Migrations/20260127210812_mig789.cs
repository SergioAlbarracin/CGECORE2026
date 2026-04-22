using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig789 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_Codigo_SubCodigo",
                table: "ConceptosHaberes",
                columns: new[] { "Codigo", "SubCodigo" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_Codigo_SubCodigo",
                table: "ConceptosHaberes");
        }
    }
}
