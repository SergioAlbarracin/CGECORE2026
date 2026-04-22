using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig229 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeZonaCivil",
                table: "Unidades",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeZonaDocente",
                table: "Unidades",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeZonaMilitar",
                table: "Unidades",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PorcentajeZonaCivil",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "PorcentajeZonaDocente",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "PorcentajeZonaMilitar",
                table: "Unidades");
        }
    }
}
