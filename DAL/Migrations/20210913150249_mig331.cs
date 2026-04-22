using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig331 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Porcentaje56",
                table: "TiposSegurosRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Porcentaje65",
                table: "TiposSegurosRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Porcentaje70",
                table: "TiposSegurosRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Porcentaje80",
                table: "TiposSegurosRenglones",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Porcentaje56",
                table: "TiposSegurosRenglones");

            migrationBuilder.DropColumn(
                name: "Porcentaje65",
                table: "TiposSegurosRenglones");

            migrationBuilder.DropColumn(
                name: "Porcentaje70",
                table: "TiposSegurosRenglones");

            migrationBuilder.DropColumn(
                name: "Porcentaje80",
                table: "TiposSegurosRenglones");
        }
    }
}
