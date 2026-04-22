using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig316 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesRenglones_Importe",
                table: "LiquidacionesRenglones",
                column: "Importe");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesRenglones_Importe",
                table: "LiquidacionesRenglones");
        }
    }
}
