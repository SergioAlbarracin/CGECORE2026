using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig584 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "PersonaReemplazaId",
                table: "ComparaRenglones",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ComparaRenglones_PersonaReemplazaId",
                table: "ComparaRenglones",
                column: "PersonaReemplazaId");

            migrationBuilder.AddForeignKey(
                name: "FK_ComparaRenglones_Personas_PersonaReemplazaId",
                table: "ComparaRenglones",
                column: "PersonaReemplazaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ComparaRenglones_Personas_PersonaReemplazaId",
                table: "ComparaRenglones");

            migrationBuilder.DropIndex(
                name: "IX_ComparaRenglones_PersonaReemplazaId",
                table: "ComparaRenglones");

            migrationBuilder.DropColumn(
                name: "PersonaReemplazaId",
                table: "ComparaRenglones");
        }
    }
}
