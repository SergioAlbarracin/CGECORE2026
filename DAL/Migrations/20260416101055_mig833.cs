using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig833 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SAFId",
                table: "Entidades",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Entidades_SAFId",
                table: "Entidades",
                column: "SAFId");

            migrationBuilder.AddForeignKey(
                name: "FK_Entidades_SAF_SAFId",
                table: "Entidades",
                column: "SAFId",
                principalTable: "SAF",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Entidades_SAF_SAFId",
                table: "Entidades");

            migrationBuilder.DropIndex(
                name: "IX_Entidades_SAFId",
                table: "Entidades");

            migrationBuilder.DropColumn(
                name: "SAFId",
                table: "Entidades");
        }
    }
}
