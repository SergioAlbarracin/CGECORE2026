using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig831 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ULHId",
                table: "Entidades",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Entidades_ULHId",
                table: "Entidades",
                column: "ULHId");

            migrationBuilder.AddForeignKey(
                name: "FK_Entidades_ULH_ULHId",
                table: "Entidades",
                column: "ULHId",
                principalTable: "ULH",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Entidades_ULH_ULHId",
                table: "Entidades");

            migrationBuilder.DropIndex(
                name: "IX_Entidades_ULHId",
                table: "Entidades");

            migrationBuilder.DropColumn(
                name: "ULHId",
                table: "Entidades");
        }
    }
}
