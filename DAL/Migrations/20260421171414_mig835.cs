using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig835 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReciboAlquilerId",
                table: "LiquidacionesRenglones",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesRenglones_ReciboAlquilerId",
                table: "LiquidacionesRenglones",
                column: "ReciboAlquilerId");

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesRenglones_RecibosAlquiler_ReciboAlquilerId",
                table: "LiquidacionesRenglones",
                column: "ReciboAlquilerId",
                principalTable: "RecibosAlquiler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesRenglones_RecibosAlquiler_ReciboAlquilerId",
                table: "LiquidacionesRenglones");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesRenglones_ReciboAlquilerId",
                table: "LiquidacionesRenglones");

            migrationBuilder.DropColumn(
                name: "ReciboAlquilerId",
                table: "LiquidacionesRenglones");
        }
    }
}
