using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig368 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ClasificadorGastosId",
                table: "LiquidacionesRenglones",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesRenglones_ClasificadorGastosId",
                table: "LiquidacionesRenglones",
                column: "ClasificadorGastosId");

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesRenglones_ClasificadorGastos_ClasificadorGastosId",
                table: "LiquidacionesRenglones",
                column: "ClasificadorGastosId",
                principalTable: "ClasificadorGastos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesRenglones_ClasificadorGastos_ClasificadorGastosId",
                table: "LiquidacionesRenglones");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesRenglones_ClasificadorGastosId",
                table: "LiquidacionesRenglones");

            migrationBuilder.DropColumn(
                name: "ClasificadorGastosId",
                table: "LiquidacionesRenglones");
        }
    }
}
