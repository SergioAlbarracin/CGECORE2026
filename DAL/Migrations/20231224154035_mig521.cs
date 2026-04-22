using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig521 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Aprobado",
                table: "Bloqueos",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "AprobadorId",
                table: "Bloqueos",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "DocumentacionRespaldatoria",
                table: "Bloqueos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoRechazo",
                table: "Bloqueos",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Rechazado",
                table: "Bloqueos",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Solicitado",
                table: "Bloqueos",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "SolicitanteId",
                table: "Bloqueos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bloqueos_AprobadorId",
                table: "Bloqueos",
                column: "AprobadorId");

            migrationBuilder.CreateIndex(
                name: "IX_Bloqueos_SolicitanteId",
                table: "Bloqueos",
                column: "SolicitanteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bloqueos_Personas_AprobadorId",
                table: "Bloqueos",
                column: "AprobadorId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bloqueos_Personas_SolicitanteId",
                table: "Bloqueos",
                column: "SolicitanteId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bloqueos_Personas_AprobadorId",
                table: "Bloqueos");

            migrationBuilder.DropForeignKey(
                name: "FK_Bloqueos_Personas_SolicitanteId",
                table: "Bloqueos");

            migrationBuilder.DropIndex(
                name: "IX_Bloqueos_AprobadorId",
                table: "Bloqueos");

            migrationBuilder.DropIndex(
                name: "IX_Bloqueos_SolicitanteId",
                table: "Bloqueos");

            migrationBuilder.DropColumn(
                name: "Aprobado",
                table: "Bloqueos");

            migrationBuilder.DropColumn(
                name: "AprobadorId",
                table: "Bloqueos");

            migrationBuilder.DropColumn(
                name: "DocumentacionRespaldatoria",
                table: "Bloqueos");

            migrationBuilder.DropColumn(
                name: "MotivoRechazo",
                table: "Bloqueos");

            migrationBuilder.DropColumn(
                name: "Rechazado",
                table: "Bloqueos");

            migrationBuilder.DropColumn(
                name: "Solicitado",
                table: "Bloqueos");

            migrationBuilder.DropColumn(
                name: "SolicitanteId",
                table: "Bloqueos");
        }
    }
}
