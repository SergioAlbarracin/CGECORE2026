using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig272 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_ULH_ULHId",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_ULHId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "ULHId",
                table: "Personas");

            migrationBuilder.AddColumn<string>(
                name: "Telefonos",
                table: "ULH",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Telefonos",
                table: "ULH");

            migrationBuilder.AddColumn<int>(
                name: "ULHId",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personas_ULHId",
                table: "Personas",
                column: "ULHId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_ULH_ULHId",
                table: "Personas",
                column: "ULHId",
                principalTable: "ULH",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
