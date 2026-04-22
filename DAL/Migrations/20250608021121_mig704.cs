using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig704 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PerfilMAEId",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personas_PerfilMAEId",
                table: "Personas",
                column: "PerfilMAEId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_Perfiles_PerfilMAEId",
                table: "Personas",
                column: "PerfilMAEId",
                principalTable: "Perfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_Perfiles_PerfilMAEId",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_PerfilMAEId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "PerfilMAEId",
                table: "Personas");
        }
    }
}
