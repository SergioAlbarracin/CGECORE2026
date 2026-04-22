using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig726 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "LiquidaCiviles",
                table: "LiquidacionesMensuales",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LiquidaDocentes",
                table: "LiquidacionesMensuales",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LiquidaMilitares",
                table: "LiquidacionesMensuales",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LiquidaCiviles",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "LiquidaDocentes",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "LiquidaMilitares",
                table: "LiquidacionesMensuales");
        }
    }
}
