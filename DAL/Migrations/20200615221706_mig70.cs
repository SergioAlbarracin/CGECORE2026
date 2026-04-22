using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig70 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OpcionesMenu_Perfiles_PerfilesId",
                table: "OpcionesMenu");

            migrationBuilder.DropIndex(
                name: "IX_OpcionesMenu_PerfilesId",
                table: "OpcionesMenu");

            migrationBuilder.DropColumn(
                name: "PerfilesId",
                table: "OpcionesMenu");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PerfilesPersonas_Perfiles_PerfilId",
                table: "PerfilesPersonas");

            migrationBuilder.DropIndex(
                name: "IX_PerfilesPersonas_PerfilId",
                table: "PerfilesPersonas");

            migrationBuilder.DropColumn(
                name: "PerfilId",
                table: "PerfilesPersonas");

            migrationBuilder.AddColumn<int>(
                name: "PerfilesPersonasId",
                table: "Perfiles",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PerfilesId",
                table: "OpcionesMenu",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Perfiles_PerfilesPersonasId",
                table: "Perfiles",
                column: "PerfilesPersonasId");

            migrationBuilder.CreateIndex(
                name: "IX_OpcionesMenu_PerfilesId",
                table: "OpcionesMenu",
                column: "PerfilesId");

            migrationBuilder.AddForeignKey(
                name: "FK_OpcionesMenu_Perfiles_PerfilesId",
                table: "OpcionesMenu",
                column: "PerfilesId",
                principalTable: "Perfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Perfiles_PerfilesPersonas_PerfilesPersonasId",
                table: "Perfiles",
                column: "PerfilesPersonasId",
                principalTable: "PerfilesPersonas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
