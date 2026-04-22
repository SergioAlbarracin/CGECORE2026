using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig306 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaHoraDesaprobacion",
                table: "DescuentosMensuales",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UsuarioDesaprobacionId",
                table: "DescuentosMensuales",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DescuentosMensuales_UsuarioDesaprobacionId",
                table: "DescuentosMensuales",
                column: "UsuarioDesaprobacionId");

            migrationBuilder.AddForeignKey(
                name: "FK_DescuentosMensuales_Personas_UsuarioDesaprobacionId",
                table: "DescuentosMensuales",
                column: "UsuarioDesaprobacionId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DescuentosMensuales_Personas_UsuarioDesaprobacionId",
                table: "DescuentosMensuales");

            migrationBuilder.DropIndex(
                name: "IX_DescuentosMensuales_UsuarioDesaprobacionId",
                table: "DescuentosMensuales");

            migrationBuilder.DropColumn(
                name: "FechaHoraDesaprobacion",
                table: "DescuentosMensuales");

            migrationBuilder.DropColumn(
                name: "UsuarioDesaprobacionId",
                table: "DescuentosMensuales");
        }
    }
}
