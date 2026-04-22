using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig367 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ClasificadorGastosId",
                table: "ConceptosHaberes",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClasificadorGastosSACId",
                table: "ConceptosHaberes",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_ClasificadorGastosId",
                table: "ConceptosHaberes",
                column: "ClasificadorGastosId");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_ClasificadorGastosSACId",
                table: "ConceptosHaberes",
                column: "ClasificadorGastosSACId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConceptosHaberes_ClasificadorGastos_ClasificadorGastosId",
                table: "ConceptosHaberes",
                column: "ClasificadorGastosId",
                principalTable: "ClasificadorGastos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ConceptosHaberes_ClasificadorGastos_ClasificadorGastosSACId",
                table: "ConceptosHaberes",
                column: "ClasificadorGastosSACId",
                principalTable: "ClasificadorGastos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConceptosHaberes_ClasificadorGastos_ClasificadorGastosId",
                table: "ConceptosHaberes");

            migrationBuilder.DropForeignKey(
                name: "FK_ConceptosHaberes_ClasificadorGastos_ClasificadorGastosSACId",
                table: "ConceptosHaberes");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_ClasificadorGastosId",
                table: "ConceptosHaberes");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_ClasificadorGastosSACId",
                table: "ConceptosHaberes");

            migrationBuilder.DropColumn(
                name: "ClasificadorGastosId",
                table: "ConceptosHaberes");

            migrationBuilder.DropColumn(
                name: "ClasificadorGastosSACId",
                table: "ConceptosHaberes");
        }
    }
}
