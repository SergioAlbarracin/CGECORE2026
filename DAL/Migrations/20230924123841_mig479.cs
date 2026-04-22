using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig479 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "NoRemunerativoCivil",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "NoRemunerativoClero",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "NoRemunerativoDocente",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "NoRemunerativoMilitar",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NoRemunerativoCivil",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "NoRemunerativoClero",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "NoRemunerativoDocente",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "NoRemunerativoMilitar",
                table: "LiquidacionesPersonas");
        }
    }
}
