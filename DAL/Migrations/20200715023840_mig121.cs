using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig121 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConceptosHaberes_ConceptosHaberes_EscalaReferenciaId",
                table: "ConceptosHaberes");

            migrationBuilder.RenameColumn(
                name: "EscalaReferenciaId",
                table: "ConceptosHaberes",
                newName: "CategoriaReferenciaId");

            migrationBuilder.RenameIndex(
                name: "IX_ConceptosHaberes_EscalaReferenciaId",
                table: "ConceptosHaberes",
                newName: "IX_ConceptosHaberes_CategoriaReferenciaId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConceptosHaberes_Categorias_CategoriaReferenciaId",
                table: "ConceptosHaberes",
                column: "CategoriaReferenciaId",
                principalTable: "Categorias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConceptosHaberes_Categorias_CategoriaReferenciaId",
                table: "ConceptosHaberes");

            migrationBuilder.RenameColumn(
                name: "CategoriaReferenciaId",
                table: "ConceptosHaberes",
                newName: "EscalaReferenciaId");

            migrationBuilder.RenameIndex(
                name: "IX_ConceptosHaberes_CategoriaReferenciaId",
                table: "ConceptosHaberes",
                newName: "IX_ConceptosHaberes_EscalaReferenciaId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConceptosHaberes_ConceptosHaberes_EscalaReferenciaId",
                table: "ConceptosHaberes",
                column: "EscalaReferenciaId",
                principalTable: "ConceptosHaberes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
