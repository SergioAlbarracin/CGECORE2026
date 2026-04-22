using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig403 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipoFamiliarId",
                table: "ConceptosHaberes",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_TipoFamiliarId",
                table: "ConceptosHaberes",
                column: "TipoFamiliarId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConceptosHaberes_Parentescos_TipoFamiliarId",
                table: "ConceptosHaberes",
                column: "TipoFamiliarId",
                principalTable: "Parentescos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConceptosHaberes_Parentescos_TipoFamiliarId",
                table: "ConceptosHaberes");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_TipoFamiliarId",
                table: "ConceptosHaberes");

            migrationBuilder.DropColumn(
                name: "TipoFamiliarId",
                table: "ConceptosHaberes");
        }
    }
}
