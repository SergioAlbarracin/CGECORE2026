using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig453 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PlantaId",
                table: "LiquidacionesPersonas",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesPersonas_PlantaId",
                table: "LiquidacionesPersonas",
                column: "PlantaId");

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesPersonas_TiposPlantas_PlantaId",
                table: "LiquidacionesPersonas",
                column: "PlantaId",
                principalTable: "TiposPlantas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesPersonas_TiposPlantas_PlantaId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesPersonas_PlantaId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "PlantaId",
                table: "LiquidacionesPersonas");
        }
    }
}
