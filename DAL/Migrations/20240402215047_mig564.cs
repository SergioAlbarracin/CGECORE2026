using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig564 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "PersonaId",
                table: "DescuentosMensualesRenglones",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DescuentosMensualesRenglones_PersonaId",
                table: "DescuentosMensualesRenglones",
                column: "PersonaId");

            migrationBuilder.AddForeignKey(
                name: "FK_DescuentosMensualesRenglones_Personas_PersonaId",
                table: "DescuentosMensualesRenglones",
                column: "PersonaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DescuentosMensualesRenglones_Personas_PersonaId",
                table: "DescuentosMensualesRenglones");

            migrationBuilder.DropIndex(
                name: "IX_DescuentosMensualesRenglones_PersonaId",
                table: "DescuentosMensualesRenglones");

            migrationBuilder.DropColumn(
                name: "PersonaId",
                table: "DescuentosMensualesRenglones");
        }
    }
}
