using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig517 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "PersonasEmbargos",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "NombreSucursal",
                table: "PersonasEmbargos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroSucursal",
                table: "PersonasEmbargos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Observaciones",
                table: "PersonasEmbargos",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Saldo",
                table: "PersonasEmbargos",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Activo",
                table: "PersonasEmbargos");

            migrationBuilder.DropColumn(
                name: "NombreSucursal",
                table: "PersonasEmbargos");

            migrationBuilder.DropColumn(
                name: "NumeroSucursal",
                table: "PersonasEmbargos");

            migrationBuilder.DropColumn(
                name: "Observaciones",
                table: "PersonasEmbargos");

            migrationBuilder.DropColumn(
                name: "Saldo",
                table: "PersonasEmbargos");
        }
    }
}
