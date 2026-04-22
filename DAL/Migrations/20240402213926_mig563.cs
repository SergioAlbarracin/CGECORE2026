using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig563 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "EnviadoPorId",
                table: "DescuentosMensuales",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaHoraEnviadoCGE",
                table: "DescuentosMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "SubidaFirmada",
                table: "DescuentosMensuales",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Token",
                table: "DescuentosMensuales",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DescuentosMensuales_EnviadoPorId",
                table: "DescuentosMensuales",
                column: "EnviadoPorId");

            migrationBuilder.AddForeignKey(
                name: "FK_DescuentosMensuales_Personas_EnviadoPorId",
                table: "DescuentosMensuales",
                column: "EnviadoPorId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DescuentosMensuales_Personas_EnviadoPorId",
                table: "DescuentosMensuales");

            migrationBuilder.DropIndex(
                name: "IX_DescuentosMensuales_EnviadoPorId",
                table: "DescuentosMensuales");

            migrationBuilder.DropColumn(
                name: "EnviadoPorId",
                table: "DescuentosMensuales");

            migrationBuilder.DropColumn(
                name: "FechaHoraEnviadoCGE",
                table: "DescuentosMensuales");

            migrationBuilder.DropColumn(
                name: "SubidaFirmada",
                table: "DescuentosMensuales");

            migrationBuilder.DropColumn(
                name: "Token",
                table: "DescuentosMensuales");
        }
    }
}
