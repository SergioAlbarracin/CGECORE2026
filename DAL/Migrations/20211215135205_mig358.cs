using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig358 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EntidadTokenId",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personas_EntidadTokenId",
                table: "Personas",
                column: "EntidadTokenId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_Entidades_EntidadTokenId",
                table: "Personas",
                column: "EntidadTokenId",
                principalTable: "Entidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_Entidades_EntidadTokenId",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_EntidadTokenId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "EntidadTokenId",
                table: "Personas");
        }
    }
}
