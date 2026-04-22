using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig820 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DependeDeId",
                table: "ConceptosHaberes",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_DependeDeId",
                table: "ConceptosHaberes",
                column: "DependeDeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConceptosHaberes_ConceptosHaberes_DependeDeId",
                table: "ConceptosHaberes",
                column: "DependeDeId",
                principalTable: "ConceptosHaberes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConceptosHaberes_ConceptosHaberes_DependeDeId",
                table: "ConceptosHaberes");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_DependeDeId",
                table: "ConceptosHaberes");

            migrationBuilder.DropColumn(
                name: "DependeDeId",
                table: "ConceptosHaberes");
        }
    }
}
