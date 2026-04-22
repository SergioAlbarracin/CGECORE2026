using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig599 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "TopeImporte",
                table: "ConceptosDeducciones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TopePorcentajeGananciaNetaAcumulada",
                table: "ConceptosDeducciones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TopePorcentajeGananciaNoImponible",
                table: "ConceptosDeducciones",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TopeImporte",
                table: "ConceptosDeducciones");

            migrationBuilder.DropColumn(
                name: "TopePorcentajeGananciaNetaAcumulada",
                table: "ConceptosDeducciones");

            migrationBuilder.DropColumn(
                name: "TopePorcentajeGananciaNoImponible",
                table: "ConceptosDeducciones");
        }
    }
}
