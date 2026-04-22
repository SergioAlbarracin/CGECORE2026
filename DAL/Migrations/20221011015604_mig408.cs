using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig408 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LiquidacionId",
                table: "PersonasEventos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEventos_LiquidacionId",
                table: "PersonasEventos",
                column: "LiquidacionId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasEventos_LiquidacionesMensuales_LiquidacionId",
                table: "PersonasEventos",
                column: "LiquidacionId",
                principalTable: "LiquidacionesMensuales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasEventos_LiquidacionesMensuales_LiquidacionId",
                table: "PersonasEventos");

            migrationBuilder.DropIndex(
                name: "IX_PersonasEventos_LiquidacionId",
                table: "PersonasEventos");

            migrationBuilder.DropColumn(
                name: "LiquidacionId",
                table: "PersonasEventos");
        }
    }
}
