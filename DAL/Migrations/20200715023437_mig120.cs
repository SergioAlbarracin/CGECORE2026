using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig120 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EscalaReferenciaId",
                table: "ConceptosHaberes",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_EscalaReferenciaId",
                table: "ConceptosHaberes",
                column: "EscalaReferenciaId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConceptosHaberes_ConceptosHaberes_EscalaReferenciaId",
                table: "ConceptosHaberes",
                column: "EscalaReferenciaId",
                principalTable: "ConceptosHaberes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConceptosHaberes_ConceptosHaberes_EscalaReferenciaId",
                table: "ConceptosHaberes");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_EscalaReferenciaId",
                table: "ConceptosHaberes");

            migrationBuilder.DropColumn(
                name: "EscalaReferenciaId",
                table: "ConceptosHaberes");
        }
    }
}
