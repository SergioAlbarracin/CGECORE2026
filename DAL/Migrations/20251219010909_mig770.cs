using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig770 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PerfilCF3Id",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personas_PerfilCF3Id",
                table: "Personas",
                column: "PerfilCF3Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_Perfiles_PerfilCF3Id",
                table: "Personas",
                column: "PerfilCF3Id",
                principalTable: "Perfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_Perfiles_PerfilCF3Id",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_PerfilCF3Id",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "PerfilCF3Id",
                table: "Personas");
        }
    }
}
