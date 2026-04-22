using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig265 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CargoGanancias",
                table: "ConceptosHaberes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RemunerativoGanancias",
                table: "ConceptosHaberes",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CargoGanancias",
                table: "ConceptosHaberes");

            migrationBuilder.DropColumn(
                name: "RemunerativoGanancias",
                table: "ConceptosHaberes");
        }
    }
}
