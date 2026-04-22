using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig381 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EjercicioId",
                table: "ContratosAlquiler",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContratosAlquiler_EjercicioId",
                table: "ContratosAlquiler",
                column: "EjercicioId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContratosAlquiler_Ejercicios_EjercicioId",
                table: "ContratosAlquiler",
                column: "EjercicioId",
                principalTable: "Ejercicios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContratosAlquiler_Ejercicios_EjercicioId",
                table: "ContratosAlquiler");

            migrationBuilder.DropIndex(
                name: "IX_ContratosAlquiler_EjercicioId",
                table: "ContratosAlquiler");

            migrationBuilder.DropColumn(
                name: "EjercicioId",
                table: "ContratosAlquiler");
        }
    }
}
