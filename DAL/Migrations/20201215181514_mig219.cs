using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig219 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FondoId",
                table: "Avisos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Avisos_FondoId",
                table: "Avisos",
                column: "FondoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Avisos_Colores_FondoId",
                table: "Avisos",
                column: "FondoId",
                principalTable: "Colores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Avisos_Colores_FondoId",
                table: "Avisos");

            migrationBuilder.DropIndex(
                name: "IX_Avisos_FondoId",
                table: "Avisos");

            migrationBuilder.DropColumn(
                name: "FondoId",
                table: "Avisos");
        }
    }
}
