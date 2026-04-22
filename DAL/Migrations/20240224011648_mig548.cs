using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig548 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DiasProporcionales",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "LiquidaEmbargos",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiasProporcionales",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "LiquidaEmbargos",
                table: "LiquidacionesPersonas");
        }
    }
}
