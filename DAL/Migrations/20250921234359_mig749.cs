using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig749 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "AutorizadorId",
                table: "ContratosAlquiler",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoRechazo",
                table: "ContratosAlquiler",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Rechazado",
                table: "ContratosAlquiler",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContratosAlquiler_AutorizadorId",
                table: "ContratosAlquiler",
                column: "AutorizadorId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContratosAlquiler_Personas_AutorizadorId",
                table: "ContratosAlquiler",
                column: "AutorizadorId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContratosAlquiler_Personas_AutorizadorId",
                table: "ContratosAlquiler");

            migrationBuilder.DropIndex(
                name: "IX_ContratosAlquiler_AutorizadorId",
                table: "ContratosAlquiler");

            migrationBuilder.DropColumn(
                name: "AutorizadorId",
                table: "ContratosAlquiler");

            migrationBuilder.DropColumn(
                name: "MotivoRechazo",
                table: "ContratosAlquiler");

            migrationBuilder.DropColumn(
                name: "Rechazado",
                table: "ContratosAlquiler");
        }
    }
}
