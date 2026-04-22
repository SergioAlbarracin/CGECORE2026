using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig256 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Debe",
                table: "PersonasConceptos");

            migrationBuilder.DropColumn(
                name: "Haber",
                table: "PersonasConceptos");

            migrationBuilder.AddColumn<bool>(
                name: "Debe",
                table: "ConceptosHaberes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Haber",
                table: "ConceptosHaberes",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Debe",
                table: "ConceptosHaberes");

            migrationBuilder.DropColumn(
                name: "Haber",
                table: "ConceptosHaberes");

            migrationBuilder.AddColumn<bool>(
                name: "Debe",
                table: "PersonasConceptos",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Haber",
                table: "PersonasConceptos",
                nullable: false,
                defaultValue: false);
        }
    }
}
