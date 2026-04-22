using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig576 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "RenglonId",
                table: "Bloqueos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bloqueos_RenglonId",
                table: "Bloqueos",
                column: "RenglonId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bloqueos_LiquidacionesRenglones_RenglonId",
                table: "Bloqueos",
                column: "RenglonId",
                principalTable: "LiquidacionesRenglones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bloqueos_LiquidacionesRenglones_RenglonId",
                table: "Bloqueos");

            migrationBuilder.DropIndex(
                name: "IX_Bloqueos_RenglonId",
                table: "Bloqueos");

            migrationBuilder.DropColumn(
                name: "RenglonId",
                table: "Bloqueos");
        }
    }
}
