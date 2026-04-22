using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig488 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ClasificadorGastosContratadoId",
                table: "ConceptosHaberes",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_ClasificadorGastosContratadoId",
                table: "ConceptosHaberes",
                column: "ClasificadorGastosContratadoId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConceptosHaberes_ClasificadorGastos_ClasificadorGastosContratadoId",
                table: "ConceptosHaberes",
                column: "ClasificadorGastosContratadoId",
                principalTable: "ClasificadorGastos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConceptosHaberes_ClasificadorGastos_ClasificadorGastosContratadoId",
                table: "ConceptosHaberes");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_ClasificadorGastosContratadoId",
                table: "ConceptosHaberes");

            migrationBuilder.DropColumn(
                name: "ClasificadorGastosContratadoId",
                table: "ConceptosHaberes");
        }
    }
}
