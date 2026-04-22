using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig270 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "RechazadaULHId",
                table: "PersonasCuentasBancarias",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonasCuentasBancarias_RechazadaULHId",
                table: "PersonasCuentasBancarias",
                column: "RechazadaULHId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasCuentasBancarias_Personas_RechazadaULHId",
                table: "PersonasCuentasBancarias",
                column: "RechazadaULHId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasCuentasBancarias_Personas_RechazadaULHId",
                table: "PersonasCuentasBancarias");

            migrationBuilder.DropIndex(
                name: "IX_PersonasCuentasBancarias_RechazadaULHId",
                table: "PersonasCuentasBancarias");

            migrationBuilder.DropColumn(
                name: "RechazadaULHId",
                table: "PersonasCuentasBancarias");
        }
    }
}
