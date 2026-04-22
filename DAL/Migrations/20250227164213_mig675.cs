using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig675 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PersonaConcetoId",
                table: "LiquidacionesRenglones",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesRenglones_PersonaConcetoId",
                table: "LiquidacionesRenglones",
                column: "PersonaConcetoId");

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesRenglones_PersonasConceptos_PersonaConcetoId",
                table: "LiquidacionesRenglones",
                column: "PersonaConcetoId",
                principalTable: "PersonasConceptos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesRenglones_PersonasConceptos_PersonaConcetoId",
                table: "LiquidacionesRenglones");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesRenglones_PersonaConcetoId",
                table: "LiquidacionesRenglones");

            migrationBuilder.DropColumn(
                name: "PersonaConcetoId",
                table: "LiquidacionesRenglones");
        }
    }
}
