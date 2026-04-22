using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig773 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ZonaId",
                table: "ContratosAlquiler",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContratosAlquiler_ZonaId",
                table: "ContratosAlquiler",
                column: "ZonaId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContratosAlquiler_ZonasUnidades_ZonaId",
                table: "ContratosAlquiler",
                column: "ZonaId",
                principalTable: "ZonasUnidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContratosAlquiler_ZonasUnidades_ZonaId",
                table: "ContratosAlquiler");

            migrationBuilder.DropIndex(
                name: "IX_ContratosAlquiler_ZonaId",
                table: "ContratosAlquiler");

            migrationBuilder.DropColumn(
                name: "ZonaId",
                table: "ContratosAlquiler");
        }
    }
}
