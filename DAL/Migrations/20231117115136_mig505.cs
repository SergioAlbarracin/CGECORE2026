using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig505 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CantidadDescontado",
                table: "DescuentosMensuales",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CantidadRechazado",
                table: "DescuentosMensuales",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CantidadRegistros",
                table: "DescuentosMensuales",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "MontoDescontado",
                table: "DescuentosMensuales",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MontoRechazado",
                table: "DescuentosMensuales",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MontoSubido",
                table: "DescuentosMensuales",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CantidadDescontado",
                table: "DescuentosMensuales");

            migrationBuilder.DropColumn(
                name: "CantidadRechazado",
                table: "DescuentosMensuales");

            migrationBuilder.DropColumn(
                name: "CantidadRegistros",
                table: "DescuentosMensuales");

            migrationBuilder.DropColumn(
                name: "MontoDescontado",
                table: "DescuentosMensuales");

            migrationBuilder.DropColumn(
                name: "MontoRechazado",
                table: "DescuentosMensuales");

            migrationBuilder.DropColumn(
                name: "MontoSubido",
                table: "DescuentosMensuales");
        }
    }
}
