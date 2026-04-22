using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig415 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ComisionArmaId",
                table: "ArmasEspecialidades",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ArmasEspecialidades_ComisionArmaId",
                table: "ArmasEspecialidades",
                column: "ComisionArmaId");

            migrationBuilder.AddForeignKey(
                name: "FK_ArmasEspecialidades_ConceptosHaberes_ComisionArmaId",
                table: "ArmasEspecialidades",
                column: "ComisionArmaId",
                principalTable: "ConceptosHaberes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ArmasEspecialidades_ConceptosHaberes_ComisionArmaId",
                table: "ArmasEspecialidades");

            migrationBuilder.DropIndex(
                name: "IX_ArmasEspecialidades_ComisionArmaId",
                table: "ArmasEspecialidades");

            migrationBuilder.DropColumn(
                name: "ComisionArmaId",
                table: "ArmasEspecialidades");
        }
    }
}
