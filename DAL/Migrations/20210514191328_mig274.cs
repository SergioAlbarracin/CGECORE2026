using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig274 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EstadoId",
                table: "Perfiles",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Perfiles_EstadoId",
                table: "Perfiles",
                column: "EstadoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Perfiles_EstadosPrestamos_EstadoId",
                table: "Perfiles",
                column: "EstadoId",
                principalTable: "EstadosPrestamos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Perfiles_EstadosPrestamos_EstadoId",
                table: "Perfiles");

            migrationBuilder.DropIndex(
                name: "IX_Perfiles_EstadoId",
                table: "Perfiles");

            migrationBuilder.DropColumn(
                name: "EstadoId",
                table: "Perfiles");
        }
    }
}
