using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig626 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Importe",
                table: "DestinosSalariosFamiliaresRenglones",
                newName: "Prenatal");

            migrationBuilder.AddColumn<decimal>(
                name: "Adopcion",
                table: "DestinosSalariosFamiliaresRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "AyudaEscolar",
                table: "DestinosSalariosFamiliaresRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Conyuge",
                table: "DestinosSalariosFamiliaresRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EscolaridadMediaSuperior",
                table: "DestinosSalariosFamiliaresRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EscolaridadPreliminar",
                table: "DestinosSalariosFamiliaresRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EscolaridadPrimaria",
                table: "DestinosSalariosFamiliaresRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FamiliaNumerosa",
                table: "DestinosSalariosFamiliaresRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Hijo",
                table: "DestinosSalariosFamiliaresRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "HijoDiscapacitado",
                table: "DestinosSalariosFamiliaresRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Matrimonio",
                table: "DestinosSalariosFamiliaresRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Nacimiento",
                table: "DestinosSalariosFamiliaresRenglones",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Adopcion",
                table: "DestinosSalariosFamiliaresRenglones");

            migrationBuilder.DropColumn(
                name: "AyudaEscolar",
                table: "DestinosSalariosFamiliaresRenglones");

            migrationBuilder.DropColumn(
                name: "Conyuge",
                table: "DestinosSalariosFamiliaresRenglones");

            migrationBuilder.DropColumn(
                name: "EscolaridadMediaSuperior",
                table: "DestinosSalariosFamiliaresRenglones");

            migrationBuilder.DropColumn(
                name: "EscolaridadPreliminar",
                table: "DestinosSalariosFamiliaresRenglones");

            migrationBuilder.DropColumn(
                name: "EscolaridadPrimaria",
                table: "DestinosSalariosFamiliaresRenglones");

            migrationBuilder.DropColumn(
                name: "FamiliaNumerosa",
                table: "DestinosSalariosFamiliaresRenglones");

            migrationBuilder.DropColumn(
                name: "Hijo",
                table: "DestinosSalariosFamiliaresRenglones");

            migrationBuilder.DropColumn(
                name: "HijoDiscapacitado",
                table: "DestinosSalariosFamiliaresRenglones");

            migrationBuilder.DropColumn(
                name: "Matrimonio",
                table: "DestinosSalariosFamiliaresRenglones");

            migrationBuilder.DropColumn(
                name: "Nacimiento",
                table: "DestinosSalariosFamiliaresRenglones");

            migrationBuilder.RenameColumn(
                name: "Prenatal",
                table: "DestinosSalariosFamiliaresRenglones",
                newName: "Importe");
        }
    }
}
