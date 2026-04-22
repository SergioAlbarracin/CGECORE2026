using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig780 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PerfilSGBId",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personas_PerfilSGBId",
                table: "Personas",
                column: "PerfilSGBId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_Perfiles_PerfilSGBId",
                table: "Personas",
                column: "PerfilSGBId",
                principalTable: "Perfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_Perfiles_PerfilSGBId",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_PerfilSGBId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "PerfilSGBId",
                table: "Personas");
        }
    }
}
