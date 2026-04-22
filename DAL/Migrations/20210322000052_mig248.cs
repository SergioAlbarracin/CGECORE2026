using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig248 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmbargoId",
                table: "LiquidacionesRenglones",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaPeriodoFinal",
                table: "LiquidacionesMensuales",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaPeriodoInicio",
                table: "LiquidacionesMensuales",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesRenglones_EmbargoId",
                table: "LiquidacionesRenglones",
                column: "EmbargoId");

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesRenglones_PersonasEmbargos_EmbargoId",
                table: "LiquidacionesRenglones",
                column: "EmbargoId",
                principalTable: "PersonasEmbargos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesRenglones_PersonasEmbargos_EmbargoId",
                table: "LiquidacionesRenglones");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesRenglones_EmbargoId",
                table: "LiquidacionesRenglones");

            migrationBuilder.DropColumn(
                name: "EmbargoId",
                table: "LiquidacionesRenglones");

            migrationBuilder.DropColumn(
                name: "FechaPeriodoFinal",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "FechaPeriodoInicio",
                table: "LiquidacionesMensuales");
        }
    }
}
