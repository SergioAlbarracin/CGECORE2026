using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig344 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaAnulado",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "PersonaAnuladoId",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnviosBNA_PersonaAnuladoId",
                table: "EnviosBNA",
                column: "PersonaAnuladoId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnviosBNA_Personas_PersonaAnuladoId",
                table: "EnviosBNA",
                column: "PersonaAnuladoId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnviosBNA_Personas_PersonaAnuladoId",
                table: "EnviosBNA");

            migrationBuilder.DropIndex(
                name: "IX_EnviosBNA_PersonaAnuladoId",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "FechaAnulado",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "PersonaAnuladoId",
                table: "EnviosBNA");
        }
    }
}
