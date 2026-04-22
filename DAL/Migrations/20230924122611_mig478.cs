using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig478 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "RemunerativoMilitar",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "RemunerativoMilitar",
                table: "ConceptosHaberes",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RemunerativoMilitar",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "RemunerativoMilitar",
                table: "ConceptosHaberes");
        }
    }
}
