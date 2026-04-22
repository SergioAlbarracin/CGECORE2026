using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig662 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "EncPreId",
                table: "ULH",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "EncSAFId",
                table: "ULH",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ULH_EncPreId",
                table: "ULH",
                column: "EncPreId");

            migrationBuilder.CreateIndex(
                name: "IX_ULH_EncSAFId",
                table: "ULH",
                column: "EncSAFId");

            migrationBuilder.AddForeignKey(
                name: "FK_ULH_Personas_EncPreId",
                table: "ULH",
                column: "EncPreId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ULH_Personas_EncSAFId",
                table: "ULH",
                column: "EncSAFId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ULH_Personas_EncPreId",
                table: "ULH");

            migrationBuilder.DropForeignKey(
                name: "FK_ULH_Personas_EncSAFId",
                table: "ULH");

            migrationBuilder.DropIndex(
                name: "IX_ULH_EncPreId",
                table: "ULH");

            migrationBuilder.DropIndex(
                name: "IX_ULH_EncSAFId",
                table: "ULH");

            migrationBuilder.DropColumn(
                name: "EncPreId",
                table: "ULH");

            migrationBuilder.DropColumn(
                name: "EncSAFId",
                table: "ULH");
        }
    }
}
