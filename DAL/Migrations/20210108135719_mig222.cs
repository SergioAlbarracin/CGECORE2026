using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig222 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PerfilId",
                table: "Avisos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Avisos_PerfilId",
                table: "Avisos",
                column: "PerfilId");

            migrationBuilder.AddForeignKey(
                name: "FK_Avisos_Perfiles_PerfilId",
                table: "Avisos",
                column: "PerfilId",
                principalTable: "Perfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Avisos_Perfiles_PerfilId",
                table: "Avisos");

            migrationBuilder.DropIndex(
                name: "IX_Avisos_PerfilId",
                table: "Avisos");

            migrationBuilder.DropColumn(
                name: "PerfilId",
                table: "Avisos");
        }
    }
}
