using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig73 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SistemaId",
                table: "Perfiles",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Perfiles_SistemaId",
                table: "Perfiles",
                column: "SistemaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Perfiles_Modulos_SistemaId",
                table: "Perfiles",
                column: "SistemaId",
                principalTable: "Modulos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Perfiles_Modulos_SistemaId",
                table: "Perfiles");

            migrationBuilder.DropIndex(
                name: "IX_Perfiles_SistemaId",
                table: "Perfiles");

            migrationBuilder.DropColumn(
                name: "SistemaId",
                table: "Perfiles");
        }
    }
}
