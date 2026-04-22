using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig650 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UnidadFinalId",
                table: "LiquidacionesPersonas",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesPersonas_UnidadFinalId",
                table: "LiquidacionesPersonas",
                column: "UnidadFinalId");

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesPersonas_Unidades_UnidadFinalId",
                table: "LiquidacionesPersonas",
                column: "UnidadFinalId",
                principalTable: "Unidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesPersonas_Unidades_UnidadFinalId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesPersonas_UnidadFinalId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "UnidadFinalId",
                table: "LiquidacionesPersonas");
        }
    }
}
