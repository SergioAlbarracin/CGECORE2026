using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig573 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "PersonaId",
                table: "LiquidacionesFamiliaresCCD",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesFamiliaresCCD_PersonaId",
                table: "LiquidacionesFamiliaresCCD",
                column: "PersonaId");

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesFamiliaresCCD_LiquidacionesPersonas_PersonaId",
                table: "LiquidacionesFamiliaresCCD",
                column: "PersonaId",
                principalTable: "LiquidacionesPersonas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesFamiliaresCCD_LiquidacionesPersonas_PersonaId",
                table: "LiquidacionesFamiliaresCCD");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesFamiliaresCCD_PersonaId",
                table: "LiquidacionesFamiliaresCCD");

            migrationBuilder.DropColumn(
                name: "PersonaId",
                table: "LiquidacionesFamiliaresCCD");
        }
    }
}
