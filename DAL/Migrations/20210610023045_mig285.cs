using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig285 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaReenviado",
                table: "EnviosBNARenglones",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ReenviadoResponsableId",
                table: "EnviosBNARenglones",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnviosBNARenglones_ReenviadoResponsableId",
                table: "EnviosBNARenglones",
                column: "ReenviadoResponsableId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnviosBNARenglones_Personas_ReenviadoResponsableId",
                table: "EnviosBNARenglones",
                column: "ReenviadoResponsableId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnviosBNARenglones_Personas_ReenviadoResponsableId",
                table: "EnviosBNARenglones");

            migrationBuilder.DropIndex(
                name: "IX_EnviosBNARenglones_ReenviadoResponsableId",
                table: "EnviosBNARenglones");

            migrationBuilder.DropColumn(
                name: "FechaReenviado",
                table: "EnviosBNARenglones");

            migrationBuilder.DropColumn(
                name: "ReenviadoResponsableId",
                table: "EnviosBNARenglones");
        }
    }
}
