using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig743 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DtoSumaFija",
                table: "ConceptosHaberes");

            migrationBuilder.AddColumn<bool>(
                name: "DtoSumaFija",
                table: "Categorias",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DtoSumaFija",
                table: "Categorias");

            migrationBuilder.AddColumn<bool>(
                name: "DtoSumaFija",
                table: "ConceptosHaberes",
                nullable: false,
                defaultValue: false);
        }
    }
}
