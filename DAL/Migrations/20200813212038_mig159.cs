using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig159 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "GestionCCD",
                table: "TiposLiquidaciones",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DocumentoFecha",
                table: "LiquidacionesPersonas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DocumentoNro",
                table: "LiquidacionesPersonas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpedienteFecha",
                table: "LiquidacionesPersonas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExpedienteNro",
                table: "LiquidacionesPersonas",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UnidadDestinoId",
                table: "LiquidacionesPersonas",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UnidadOrigenId",
                table: "LiquidacionesPersonas",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumeroCCD",
                table: "LiquidacionesMensuales",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesPersonas_UnidadDestinoId",
                table: "LiquidacionesPersonas",
                column: "UnidadDestinoId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesPersonas_UnidadOrigenId",
                table: "LiquidacionesPersonas",
                column: "UnidadOrigenId");

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesPersonas_Unidades_UnidadDestinoId",
                table: "LiquidacionesPersonas",
                column: "UnidadDestinoId",
                principalTable: "Unidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesPersonas_Unidades_UnidadOrigenId",
                table: "LiquidacionesPersonas",
                column: "UnidadOrigenId",
                principalTable: "Unidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesPersonas_Unidades_UnidadDestinoId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesPersonas_Unidades_UnidadOrigenId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesPersonas_UnidadDestinoId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesPersonas_UnidadOrigenId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "GestionCCD",
                table: "TiposLiquidaciones");

            migrationBuilder.DropColumn(
                name: "DocumentoFecha",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "DocumentoNro",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "ExpedienteFecha",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "ExpedienteNro",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "UnidadDestinoId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "UnidadOrigenId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "NumeroCCD",
                table: "LiquidacionesMensuales");
        }
    }
}
