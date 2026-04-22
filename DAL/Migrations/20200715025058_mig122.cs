using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig122 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "PorcentajeFijoBruto",
                table: "TiposConceptos",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PorcentajeFijoEscala",
                table: "TiposConceptos",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeFijo",
                table: "ConceptosHaberes",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PorcentajeFijoBruto",
                table: "TiposConceptos");

            migrationBuilder.DropColumn(
                name: "PorcentajeFijoEscala",
                table: "TiposConceptos");

            migrationBuilder.DropColumn(
                name: "PorcentajeFijo",
                table: "ConceptosHaberes");
        }
    }
}
