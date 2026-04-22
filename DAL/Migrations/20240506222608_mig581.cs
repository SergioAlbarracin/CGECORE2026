using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig581 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaHoraModificacion",
                table: "Entidades",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TopeCuotaSocial",
                table: "Entidades",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "Token",
                table: "DocumentosGlobales",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosGlobales_Token",
                table: "DocumentosGlobales",
                column: "Token");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DocumentosGlobales_Token",
                table: "DocumentosGlobales");

            migrationBuilder.DropColumn(
                name: "FechaHoraModificacion",
                table: "Entidades");

            migrationBuilder.DropColumn(
                name: "TopeCuotaSocial",
                table: "Entidades");

            migrationBuilder.AlterColumn<string>(
                name: "Token",
                table: "DocumentosGlobales",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
