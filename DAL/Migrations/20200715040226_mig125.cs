using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig125 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "PorcentajeFijoRemunerativo",
                table: "TiposConceptos",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Remunerativo",
                table: "ConceptosHaberes",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PorcentajeFijoRemunerativo",
                table: "TiposConceptos");

            migrationBuilder.DropColumn(
                name: "Remunerativo",
                table: "ConceptosHaberes");
        }
    }
}
