using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig520 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "AprobadorUnidadId",
                table: "Prestamos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_AprobadorUnidadId",
                table: "Prestamos",
                column: "AprobadorUnidadId");

            migrationBuilder.AddForeignKey(
                name: "FK_Prestamos_Personas_AprobadorUnidadId",
                table: "Prestamos",
                column: "AprobadorUnidadId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Prestamos_Personas_AprobadorUnidadId",
                table: "Prestamos");

            migrationBuilder.DropIndex(
                name: "IX_Prestamos_AprobadorUnidadId",
                table: "Prestamos");

            migrationBuilder.DropColumn(
                name: "AprobadorUnidadId",
                table: "Prestamos");
        }
    }
}
