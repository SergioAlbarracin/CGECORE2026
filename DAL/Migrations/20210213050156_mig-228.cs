using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig228 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "UnidadRetributivaCivil",
                table: "LiquidacionesMensuales",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "UnidadRetributivaDocente",
                table: "LiquidacionesMensuales",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UnidadRetributivaCivil",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "UnidadRetributivaDocente",
                table: "LiquidacionesMensuales");
        }
    }
}
