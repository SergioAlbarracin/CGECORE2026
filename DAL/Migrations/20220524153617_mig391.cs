using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig391 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaHoraGeneracion",
                table: "LiquidacionesAnexosDGAF",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "UsuarioGeneradorId",
                table: "LiquidacionesAnexosDGAF",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesAnexosDGAF_UsuarioGeneradorId",
                table: "LiquidacionesAnexosDGAF",
                column: "UsuarioGeneradorId");

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesAnexosDGAF_Personas_UsuarioGeneradorId",
                table: "LiquidacionesAnexosDGAF",
                column: "UsuarioGeneradorId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesAnexosDGAF_Personas_UsuarioGeneradorId",
                table: "LiquidacionesAnexosDGAF");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesAnexosDGAF_UsuarioGeneradorId",
                table: "LiquidacionesAnexosDGAF");

            migrationBuilder.DropColumn(
                name: "FechaHoraGeneracion",
                table: "LiquidacionesAnexosDGAF");

            migrationBuilder.DropColumn(
                name: "UsuarioGeneradorId",
                table: "LiquidacionesAnexosDGAF");
        }
    }
}
