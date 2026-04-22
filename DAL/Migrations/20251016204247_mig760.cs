using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig760 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Rendicion",
                table: "DocumentacionMensualCasinos",
                newName: "RelacionComprobantes");

            migrationBuilder.AddColumn<DateTime>(
                name: "Aprobado",
                table: "DocumentacionMensualCasinos",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Balance",
                table: "DocumentacionMensualCasinos",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "ConciliacionBancaria",
                table: "DocumentacionMensualCasinos",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "EstadoEconomicoFinanciero",
                table: "DocumentacionMensualCasinos",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "EstadoEjecucion",
                table: "DocumentacionMensualCasinos",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Rechazado",
                table: "DocumentacionMensualCasinos",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UsuarioAprobacionId",
                table: "DocumentacionMensualCasinos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DocumentacionMensualCasinos_UsuarioAprobacionId",
                table: "DocumentacionMensualCasinos",
                column: "UsuarioAprobacionId");

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentacionMensualCasinos_Personas_UsuarioAprobacionId",
                table: "DocumentacionMensualCasinos",
                column: "UsuarioAprobacionId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DocumentacionMensualCasinos_Personas_UsuarioAprobacionId",
                table: "DocumentacionMensualCasinos");

            migrationBuilder.DropIndex(
                name: "IX_DocumentacionMensualCasinos_UsuarioAprobacionId",
                table: "DocumentacionMensualCasinos");

            migrationBuilder.DropColumn(
                name: "Aprobado",
                table: "DocumentacionMensualCasinos");

            migrationBuilder.DropColumn(
                name: "Balance",
                table: "DocumentacionMensualCasinos");

            migrationBuilder.DropColumn(
                name: "ConciliacionBancaria",
                table: "DocumentacionMensualCasinos");

            migrationBuilder.DropColumn(
                name: "EstadoEconomicoFinanciero",
                table: "DocumentacionMensualCasinos");

            migrationBuilder.DropColumn(
                name: "EstadoEjecucion",
                table: "DocumentacionMensualCasinos");

            migrationBuilder.DropColumn(
                name: "Rechazado",
                table: "DocumentacionMensualCasinos");

            migrationBuilder.DropColumn(
                name: "UsuarioAprobacionId",
                table: "DocumentacionMensualCasinos");

            migrationBuilder.RenameColumn(
                name: "RelacionComprobantes",
                table: "DocumentacionMensualCasinos",
                newName: "Rendicion");
        }
    }
}
