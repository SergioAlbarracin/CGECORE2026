using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig240 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ConceptoId",
                table: "Bloqueos",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Importe",
                table: "Bloqueos",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_Bloqueos_ConceptoId",
                table: "Bloqueos",
                column: "ConceptoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bloqueos_ConceptosHaberes_ConceptoId",
                table: "Bloqueos",
                column: "ConceptoId",
                principalTable: "ConceptosHaberes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bloqueos_ConceptosHaberes_ConceptoId",
                table: "Bloqueos");

            migrationBuilder.DropIndex(
                name: "IX_Bloqueos_ConceptoId",
                table: "Bloqueos");

            migrationBuilder.DropColumn(
                name: "ConceptoId",
                table: "Bloqueos");

            migrationBuilder.DropColumn(
                name: "Importe",
                table: "Bloqueos");
        }
    }
}
