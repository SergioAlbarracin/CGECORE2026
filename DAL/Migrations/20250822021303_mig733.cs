using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig733 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "OrigenId",
                table: "MensajesMateo",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MensajesMateo_OrigenId",
                table: "MensajesMateo",
                column: "OrigenId");

            migrationBuilder.AddForeignKey(
                name: "FK_MensajesMateo_Personas_OrigenId",
                table: "MensajesMateo",
                column: "OrigenId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MensajesMateo_Personas_OrigenId",
                table: "MensajesMateo");

            migrationBuilder.DropIndex(
                name: "IX_MensajesMateo_OrigenId",
                table: "MensajesMateo");

            migrationBuilder.DropColumn(
                name: "OrigenId",
                table: "MensajesMateo");
        }
    }
}
