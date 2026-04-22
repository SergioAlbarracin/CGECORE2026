using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig575 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "SituacionFallecimiento",
                table: "Categorias",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SituacionInutilizacion",
                table: "Categorias",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SituacionFallecimiento",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "SituacionInutilizacion",
                table: "Categorias");
        }
    }
}
