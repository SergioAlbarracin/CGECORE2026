using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig126 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ViaticosCabecera_SAF_SAFId",
                table: "ViaticosCabecera");

            migrationBuilder.DropIndex(
                name: "IX_ViaticosCabecera_SAFId",
                table: "ViaticosCabecera");

            migrationBuilder.DropColumn(
                name: "SAFId",
                table: "ViaticosCabecera");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SAFId",
                table: "ViaticosCabecera",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ViaticosCabecera_SAFId",
                table: "ViaticosCabecera",
                column: "SAFId");

            migrationBuilder.AddForeignKey(
                name: "FK_ViaticosCabecera_SAF_SAFId",
                table: "ViaticosCabecera",
                column: "SAFId",
                principalTable: "SAF",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
