using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig534 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LiquidacionActivacionId",
                table: "PersonasEmbargos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEmbargos_LiquidacionActivacionId",
                table: "PersonasEmbargos",
                column: "LiquidacionActivacionId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasEmbargos_LiquidacionesMensuales_LiquidacionActivacionId",
                table: "PersonasEmbargos",
                column: "LiquidacionActivacionId",
                principalTable: "LiquidacionesMensuales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasEmbargos_LiquidacionesMensuales_LiquidacionActivacionId",
                table: "PersonasEmbargos");

            migrationBuilder.DropIndex(
                name: "IX_PersonasEmbargos_LiquidacionActivacionId",
                table: "PersonasEmbargos");

            migrationBuilder.DropColumn(
                name: "LiquidacionActivacionId",
                table: "PersonasEmbargos");
        }
    }
}
