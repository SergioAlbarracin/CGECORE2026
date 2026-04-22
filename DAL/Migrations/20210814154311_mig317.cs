using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig317 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CantidadMeses",
                table: "TiposSegurosRenglones",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Coeficiente",
                table: "TiposSegurosRenglones",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CantidadMeses",
                table: "TiposSegurosRenglones");

            migrationBuilder.DropColumn(
                name: "Coeficiente",
                table: "TiposSegurosRenglones");
        }
    }
}
