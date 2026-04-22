using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig593 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReliquidaId",
                table: "LiquidacionesVarias",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesVarias_ReliquidaId",
                table: "LiquidacionesVarias",
                column: "ReliquidaId");

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesVarias_LiquidacionesVarias_ReliquidaId",
                table: "LiquidacionesVarias",
                column: "ReliquidaId",
                principalTable: "LiquidacionesVarias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesVarias_LiquidacionesVarias_ReliquidaId",
                table: "LiquidacionesVarias");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesVarias_ReliquidaId",
                table: "LiquidacionesVarias");

            migrationBuilder.DropColumn(
                name: "ReliquidaId",
                table: "LiquidacionesVarias");
        }
    }
}
