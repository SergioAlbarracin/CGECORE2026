using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig699 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "BajaPersona",
                table: "Bloqueos",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BajaPersonaReal",
                table: "Bloqueos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TipoBajaId",
                table: "Bloqueos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bloqueos_TipoBajaId",
                table: "Bloqueos",
                column: "TipoBajaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bloqueos_TiposBajas_TipoBajaId",
                table: "Bloqueos",
                column: "TipoBajaId",
                principalTable: "TiposBajas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bloqueos_TiposBajas_TipoBajaId",
                table: "Bloqueos");

            migrationBuilder.DropIndex(
                name: "IX_Bloqueos_TipoBajaId",
                table: "Bloqueos");

            migrationBuilder.DropColumn(
                name: "BajaPersona",
                table: "Bloqueos");

            migrationBuilder.DropColumn(
                name: "BajaPersonaReal",
                table: "Bloqueos");

            migrationBuilder.DropColumn(
                name: "TipoBajaId",
                table: "Bloqueos");
        }
    }
}
