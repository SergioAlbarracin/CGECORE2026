using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig512 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "LiquidaDescuentosDeLey",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LiquidaDescuentosEntidades",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LiquidaDescuentosDeLey",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "LiquidaDescuentosEntidades",
                table: "LiquidacionesPersonas");
        }
    }
}
