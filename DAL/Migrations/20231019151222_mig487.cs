using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig487 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ClasificadorGastosTemporarioId",
                table: "ConceptosHaberes",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_ClasificadorGastosTemporarioId",
                table: "ConceptosHaberes",
                column: "ClasificadorGastosTemporarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConceptosHaberes_ClasificadorGastos_ClasificadorGastosTemporarioId",
                table: "ConceptosHaberes",
                column: "ClasificadorGastosTemporarioId",
                principalTable: "ClasificadorGastos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConceptosHaberes_ClasificadorGastos_ClasificadorGastosTemporarioId",
                table: "ConceptosHaberes");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_ClasificadorGastosTemporarioId",
                table: "ConceptosHaberes");

            migrationBuilder.DropColumn(
                name: "ClasificadorGastosTemporarioId",
                table: "ConceptosHaberes");
        }
    }
}
