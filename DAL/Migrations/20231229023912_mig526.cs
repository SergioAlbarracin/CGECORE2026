using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig526 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmbargoId",
                table: "Bloqueos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bloqueos_EmbargoId",
                table: "Bloqueos",
                column: "EmbargoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bloqueos_PersonasEmbargos_EmbargoId",
                table: "Bloqueos",
                column: "EmbargoId",
                principalTable: "PersonasEmbargos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bloqueos_PersonasEmbargos_EmbargoId",
                table: "Bloqueos");

            migrationBuilder.DropIndex(
                name: "IX_Bloqueos_EmbargoId",
                table: "Bloqueos");

            migrationBuilder.DropColumn(
                name: "EmbargoId",
                table: "Bloqueos");
        }
    }
}
