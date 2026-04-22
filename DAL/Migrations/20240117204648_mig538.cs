using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig538 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TipoSIRHU",
                table: "LiquidacionesRenglones");

            migrationBuilder.AddColumn<string>(
                name: "TipoSIRHU",
                table: "ConceptosHaberes",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TipoSIRHU",
                table: "ConceptosHaberes");

            migrationBuilder.AddColumn<string>(
                name: "TipoSIRHU",
                table: "LiquidacionesRenglones",
                nullable: true);
        }
    }
}
