using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig188 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DependenciaULHId",
                table: "LiquidacionesULH",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesULH_DependenciaULHId",
                table: "LiquidacionesULH",
                column: "DependenciaULHId");

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesULH_DependenciasULH_DependenciaULHId",
                table: "LiquidacionesULH",
                column: "DependenciaULHId",
                principalTable: "DependenciasULH",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesULH_DependenciasULH_DependenciaULHId",
                table: "LiquidacionesULH");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesULH_DependenciaULHId",
                table: "LiquidacionesULH");

            migrationBuilder.DropColumn(
                name: "DependenciaULHId",
                table: "LiquidacionesULH");
        }
    }
}
