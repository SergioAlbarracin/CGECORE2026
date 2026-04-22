using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig253 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Civil",
                table: "TiposPersonal",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Docente",
                table: "TiposPersonal",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Militar",
                table: "TiposPersonal",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PCI",
                table: "TiposPersonal",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CalculoCodigo",
                table: "TiposConceptos",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "TokenPersona",
                table: "Prestamos",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "GeneraToken",
                table: "Entidades",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Civil",
                table: "TiposPersonal");

            migrationBuilder.DropColumn(
                name: "Docente",
                table: "TiposPersonal");

            migrationBuilder.DropColumn(
                name: "Militar",
                table: "TiposPersonal");

            migrationBuilder.DropColumn(
                name: "PCI",
                table: "TiposPersonal");

            migrationBuilder.DropColumn(
                name: "CalculoCodigo",
                table: "TiposConceptos");

            migrationBuilder.DropColumn(
                name: "TokenPersona",
                table: "Prestamos");

            migrationBuilder.DropColumn(
                name: "GeneraToken",
                table: "Entidades");
        }
    }
}
