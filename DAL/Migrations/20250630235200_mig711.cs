using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig711 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaHoraFirmaS1",
                table: "FichasSeguros",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FirmaOlograficaS1",
                table: "FichasSeguros",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FirmanteS1Id",
                table: "FichasSeguros",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FichasSeguros_FirmanteS1Id",
                table: "FichasSeguros",
                column: "FirmanteS1Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FichasSeguros_Personas_FirmanteS1Id",
                table: "FichasSeguros",
                column: "FirmanteS1Id",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FichasSeguros_Personas_FirmanteS1Id",
                table: "FichasSeguros");

            migrationBuilder.DropIndex(
                name: "IX_FichasSeguros_FirmanteS1Id",
                table: "FichasSeguros");

            migrationBuilder.DropColumn(
                name: "FechaHoraFirmaS1",
                table: "FichasSeguros");

            migrationBuilder.DropColumn(
                name: "FirmaOlograficaS1",
                table: "FichasSeguros");

            migrationBuilder.DropColumn(
                name: "FirmanteS1Id",
                table: "FichasSeguros");
        }
    }
}
