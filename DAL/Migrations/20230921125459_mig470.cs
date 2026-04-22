using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig470 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<double>(
                name: "UnidadRetributivaDocente",
                table: "LiquidacionesMensuales",
                nullable: false,
                oldClrType: typeof(decimal));

            migrationBuilder.AlterColumn<double>(
                name: "UnidadRetributivaCivil",
                table: "LiquidacionesMensuales",
                nullable: false,
                oldClrType: typeof(decimal));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "UnidadRetributivaDocente",
                table: "LiquidacionesMensuales",
                nullable: false,
                oldClrType: typeof(double));

            migrationBuilder.AlterColumn<decimal>(
                name: "UnidadRetributivaCivil",
                table: "LiquidacionesMensuales",
                nullable: false,
                oldClrType: typeof(double));
        }
    }
}
