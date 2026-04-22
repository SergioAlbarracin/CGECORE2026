using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig468 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ModificaCCDId",
                table: "LiquidacionesPersonas",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesPersonas_ModificaCCDId",
                table: "LiquidacionesPersonas",
                column: "ModificaCCDId");

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesPersonas_LiquidacionesPersonas_ModificaCCDId",
                table: "LiquidacionesPersonas",
                column: "ModificaCCDId",
                principalTable: "LiquidacionesPersonas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesPersonas_LiquidacionesPersonas_ModificaCCDId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesPersonas_ModificaCCDId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "ModificaCCDId",
                table: "LiquidacionesPersonas");
        }
    }
}
