using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig85 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_DescuentosMensualesRenglones_ImporteCuota",
                table: "DescuentosMensualesRenglones",
                column: "ImporteCuota");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DescuentosMensualesRenglones_ImporteCuota",
                table: "DescuentosMensualesRenglones");
        }
    }
}
