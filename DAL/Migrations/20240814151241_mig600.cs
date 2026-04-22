using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig600 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Aportes",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OSocial",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Sindicatos",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Aportes",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "OSocial",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "Sindicatos",
                table: "LiquidacionesPersonas");
        }
    }
}
