using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig398 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ComisionDescuentoId",
                table: "Unidades",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Unidades_ComisionDescuentoId",
                table: "Unidades",
                column: "ComisionDescuentoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Unidades_ConceptosHaberes_ComisionDescuentoId",
                table: "Unidades",
                column: "ComisionDescuentoId",
                principalTable: "ConceptosHaberes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Unidades_ConceptosHaberes_ComisionDescuentoId",
                table: "Unidades");

            migrationBuilder.DropIndex(
                name: "IX_Unidades_ComisionDescuentoId",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "ComisionDescuentoId",
                table: "Unidades");
        }
    }
}
