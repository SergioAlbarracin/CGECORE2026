using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig366 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EntidadId",
                table: "ConceptosHaberes",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_EntidadId",
                table: "ConceptosHaberes",
                column: "EntidadId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConceptosHaberes_Entidades_EntidadId",
                table: "ConceptosHaberes",
                column: "EntidadId",
                principalTable: "Entidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConceptosHaberes_Entidades_EntidadId",
                table: "ConceptosHaberes");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_EntidadId",
                table: "ConceptosHaberes");

            migrationBuilder.DropColumn(
                name: "EntidadId",
                table: "ConceptosHaberes");
        }
    }
}
