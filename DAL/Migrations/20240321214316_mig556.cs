using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig556 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipoId",
                table: "EscalasIncapacidades",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EscalasIncapacidades_TipoId",
                table: "EscalasIncapacidades",
                column: "TipoId");

            migrationBuilder.AddForeignKey(
                name: "FK_EscalasIncapacidades_TiposLiquidacionesVarias_TipoId",
                table: "EscalasIncapacidades",
                column: "TipoId",
                principalTable: "TiposLiquidacionesVarias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EscalasIncapacidades_TiposLiquidacionesVarias_TipoId",
                table: "EscalasIncapacidades");

            migrationBuilder.DropIndex(
                name: "IX_EscalasIncapacidades_TipoId",
                table: "EscalasIncapacidades");

            migrationBuilder.DropColumn(
                name: "TipoId",
                table: "EscalasIncapacidades");
        }
    }
}
