using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig202 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LiquidacionAltaId",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personas_LiquidacionAltaId",
                table: "Personas",
                column: "LiquidacionAltaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_LiquidacionesMensuales_LiquidacionAltaId",
                table: "Personas",
                column: "LiquidacionAltaId",
                principalTable: "LiquidacionesMensuales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_LiquidacionesMensuales_LiquidacionAltaId",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_LiquidacionAltaId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "LiquidacionAltaId",
                table: "Personas");
        }
    }
}
