using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig586 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AnulaFirma",
                table: "DescuentosMensuales",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UsuarioAnulaFirmaId",
                table: "DescuentosMensuales",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DescuentosMensuales_UsuarioAnulaFirmaId",
                table: "DescuentosMensuales",
                column: "UsuarioAnulaFirmaId");

            migrationBuilder.AddForeignKey(
                name: "FK_DescuentosMensuales_Personas_UsuarioAnulaFirmaId",
                table: "DescuentosMensuales",
                column: "UsuarioAnulaFirmaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DescuentosMensuales_Personas_UsuarioAnulaFirmaId",
                table: "DescuentosMensuales");

            migrationBuilder.DropIndex(
                name: "IX_DescuentosMensuales_UsuarioAnulaFirmaId",
                table: "DescuentosMensuales");

            migrationBuilder.DropColumn(
                name: "AnulaFirma",
                table: "DescuentosMensuales");

            migrationBuilder.DropColumn(
                name: "UsuarioAnulaFirmaId",
                table: "DescuentosMensuales");
        }
    }
}
