using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig485 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "RemunerativoOSCivil",
                table: "ConceptosHaberes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RemunerativoOSClero",
                table: "ConceptosHaberes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RemunerativoOSDocente",
                table: "ConceptosHaberes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RemunerativoOSMilitar",
                table: "ConceptosHaberes",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RemunerativoOSCivil",
                table: "ConceptosHaberes");

            migrationBuilder.DropColumn(
                name: "RemunerativoOSClero",
                table: "ConceptosHaberes");

            migrationBuilder.DropColumn(
                name: "RemunerativoOSDocente",
                table: "ConceptosHaberes");

            migrationBuilder.DropColumn(
                name: "RemunerativoOSMilitar",
                table: "ConceptosHaberes");
        }
    }
}
