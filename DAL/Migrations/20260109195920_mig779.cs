using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig779 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "AutorizadorS1Id",
                table: "ContratosAlquiler",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContratosAlquiler_AutorizadorS1Id",
                table: "ContratosAlquiler",
                column: "AutorizadorS1Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContratosAlquiler_Personas_AutorizadorS1Id",
                table: "ContratosAlquiler",
                column: "AutorizadorS1Id",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContratosAlquiler_Personas_AutorizadorS1Id",
                table: "ContratosAlquiler");

            migrationBuilder.DropIndex(
                name: "IX_ContratosAlquiler_AutorizadorS1Id",
                table: "ContratosAlquiler");

            migrationBuilder.DropColumn(
                name: "AutorizadorS1Id",
                table: "ContratosAlquiler");
        }
    }
}
