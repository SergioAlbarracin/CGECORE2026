using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig324 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_DescuentosMensualesRenglones_LiquidacionRenglonCivilId",
                table: "DescuentosMensualesRenglones",
                column: "LiquidacionRenglonCivilId");

            migrationBuilder.CreateIndex(
                name: "IX_DescuentosMensualesRenglones_LiquidacionRenglonId",
                table: "DescuentosMensualesRenglones",
                column: "LiquidacionRenglonId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DescuentosMensualesRenglones_LiquidacionRenglonCivilId",
                table: "DescuentosMensualesRenglones");

            migrationBuilder.DropIndex(
                name: "IX_DescuentosMensualesRenglones_LiquidacionRenglonId",
                table: "DescuentosMensualesRenglones");
        }
    }
}
