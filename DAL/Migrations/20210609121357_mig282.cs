using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig282 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaPagado",
                table: "EnviosBNARenglones",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaRechazado",
                table: "EnviosBNARenglones",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "PagadoResponsableId",
                table: "EnviosBNARenglones",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "RechazadoResponsableId",
                table: "EnviosBNARenglones",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnviosBNARenglones_PagadoResponsableId",
                table: "EnviosBNARenglones",
                column: "PagadoResponsableId");

            migrationBuilder.CreateIndex(
                name: "IX_EnviosBNARenglones_RechazadoResponsableId",
                table: "EnviosBNARenglones",
                column: "RechazadoResponsableId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnviosBNARenglones_Personas_PagadoResponsableId",
                table: "EnviosBNARenglones",
                column: "PagadoResponsableId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnviosBNARenglones_Personas_RechazadoResponsableId",
                table: "EnviosBNARenglones",
                column: "RechazadoResponsableId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnviosBNARenglones_Personas_PagadoResponsableId",
                table: "EnviosBNARenglones");

            migrationBuilder.DropForeignKey(
                name: "FK_EnviosBNARenglones_Personas_RechazadoResponsableId",
                table: "EnviosBNARenglones");

            migrationBuilder.DropIndex(
                name: "IX_EnviosBNARenglones_PagadoResponsableId",
                table: "EnviosBNARenglones");

            migrationBuilder.DropIndex(
                name: "IX_EnviosBNARenglones_RechazadoResponsableId",
                table: "EnviosBNARenglones");

            migrationBuilder.DropColumn(
                name: "FechaPagado",
                table: "EnviosBNARenglones");

            migrationBuilder.DropColumn(
                name: "FechaRechazado",
                table: "EnviosBNARenglones");

            migrationBuilder.DropColumn(
                name: "PagadoResponsableId",
                table: "EnviosBNARenglones");

            migrationBuilder.DropColumn(
                name: "RechazadoResponsableId",
                table: "EnviosBNARenglones");
        }
    }
}
