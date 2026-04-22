using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig54e : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ConceptoHaberCargaId",
                table: "ConceptosDescuentos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosDescuentos_ConceptoHaberCargaId",
                table: "ConceptosDescuentos",
                column: "ConceptoHaberCargaId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConceptosDescuentos_ConceptosHaberes_ConceptoHaberCargaId",
                table: "ConceptosDescuentos",
                column: "ConceptoHaberCargaId",
                principalTable: "ConceptosHaberes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConceptosDescuentos_ConceptosHaberes_ConceptoHaberCargaId",
                table: "ConceptosDescuentos");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosDescuentos_ConceptoHaberCargaId",
                table: "ConceptosDescuentos");

            migrationBuilder.DropColumn(
                name: "ConceptoHaberCargaId",
                table: "ConceptosDescuentos");
        }
    }
}
