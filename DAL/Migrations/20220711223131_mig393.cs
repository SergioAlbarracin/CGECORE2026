using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig393 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "UsuarioId",
                table: "LiquidacionesPersonas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesPersonas_UsuarioId",
                table: "LiquidacionesPersonas",
                column: "UsuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesPersonas_Personas_UsuarioId",
                table: "LiquidacionesPersonas",
                column: "UsuarioId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesPersonas_Personas_UsuarioId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesPersonas_UsuarioId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "UsuarioId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "LiquidacionesMensuales");
        }
    }
}
