using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig627 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Adopcion",
                table: "PersonasExterior",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AyudaEscolar",
                table: "PersonasExterior",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Conyuge",
                table: "PersonasExterior",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EscolaridadMediaSuperior",
                table: "PersonasExterior",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EscolaridadPreliminar",
                table: "PersonasExterior",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EscolaridadPrimaria",
                table: "PersonasExterior",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FamiliaNumerosa",
                table: "PersonasExterior",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Hijo",
                table: "PersonasExterior",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HijoDiscapacitado",
                table: "PersonasExterior",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Matrimonio",
                table: "PersonasExterior",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Nacimiento",
                table: "PersonasExterior",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Prenatal",
                table: "PersonasExterior",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Adopcion",
                table: "PersonasExterior");

            migrationBuilder.DropColumn(
                name: "AyudaEscolar",
                table: "PersonasExterior");

            migrationBuilder.DropColumn(
                name: "Conyuge",
                table: "PersonasExterior");

            migrationBuilder.DropColumn(
                name: "EscolaridadMediaSuperior",
                table: "PersonasExterior");

            migrationBuilder.DropColumn(
                name: "EscolaridadPreliminar",
                table: "PersonasExterior");

            migrationBuilder.DropColumn(
                name: "EscolaridadPrimaria",
                table: "PersonasExterior");

            migrationBuilder.DropColumn(
                name: "FamiliaNumerosa",
                table: "PersonasExterior");

            migrationBuilder.DropColumn(
                name: "Hijo",
                table: "PersonasExterior");

            migrationBuilder.DropColumn(
                name: "HijoDiscapacitado",
                table: "PersonasExterior");

            migrationBuilder.DropColumn(
                name: "Matrimonio",
                table: "PersonasExterior");

            migrationBuilder.DropColumn(
                name: "Nacimiento",
                table: "PersonasExterior");

            migrationBuilder.DropColumn(
                name: "Prenatal",
                table: "PersonasExterior");
        }
    }
}
