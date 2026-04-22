using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig658 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AnoLiquidacionAnterior",
                table: "LiquidacionesVarias",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NumeroLiquidacionAnterior",
                table: "LiquidacionesVarias",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AnoLiquidacionAnterior",
                table: "LiquidacionesVarias");

            migrationBuilder.DropColumn(
                name: "NumeroLiquidacionAnterior",
                table: "LiquidacionesVarias");
        }
    }
}
