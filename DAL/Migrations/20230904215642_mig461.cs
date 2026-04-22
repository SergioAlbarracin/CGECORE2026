using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig461 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AsignacionGrado",
                table: "EscalasRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TramoAvanzado",
                table: "EscalasRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TramoIntermedio",
                table: "EscalasRenglones",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AsignacionGrado",
                table: "EscalasRenglones");

            migrationBuilder.DropColumn(
                name: "TramoAvanzado",
                table: "EscalasRenglones");

            migrationBuilder.DropColumn(
                name: "TramoIntermedio",
                table: "EscalasRenglones");
        }
    }
}
