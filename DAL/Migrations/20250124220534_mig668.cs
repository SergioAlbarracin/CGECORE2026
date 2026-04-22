using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig668 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "UsuarioBajaId",
                table: "liquidacionesJuiciosCabecera",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_liquidacionesJuiciosCabecera_UsuarioBajaId",
                table: "liquidacionesJuiciosCabecera",
                column: "UsuarioBajaId");

            migrationBuilder.AddForeignKey(
                name: "FK_liquidacionesJuiciosCabecera_Personas_UsuarioBajaId",
                table: "liquidacionesJuiciosCabecera",
                column: "UsuarioBajaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_liquidacionesJuiciosCabecera_Personas_UsuarioBajaId",
                table: "liquidacionesJuiciosCabecera");

            migrationBuilder.DropIndex(
                name: "IX_liquidacionesJuiciosCabecera_UsuarioBajaId",
                table: "liquidacionesJuiciosCabecera");

            migrationBuilder.DropColumn(
                name: "UsuarioBajaId",
                table: "liquidacionesJuiciosCabecera");
        }
    }
}
