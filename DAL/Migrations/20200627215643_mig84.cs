using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig84 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_DescuentosMensualesRenglones_ImporteDescontado",
                table: "DescuentosMensualesRenglones",
                column: "ImporteDescontado");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DescuentosMensualesRenglones_ImporteDescontado",
                table: "DescuentosMensualesRenglones");
        }
    }
}
