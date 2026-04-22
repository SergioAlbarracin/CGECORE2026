using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig329 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Cuota65",
                table: "TiposSegurosRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Cuota70",
                table: "TiposSegurosRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Cuota80",
                table: "TiposSegurosRenglones",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cuota65",
                table: "TiposSegurosRenglones");

            migrationBuilder.DropColumn(
                name: "Cuota70",
                table: "TiposSegurosRenglones");

            migrationBuilder.DropColumn(
                name: "Cuota80",
                table: "TiposSegurosRenglones");
        }
    }
}
