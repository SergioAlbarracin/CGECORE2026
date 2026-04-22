using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig766 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Acta",
                table: "DocumentacionMensualCasinos",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "ChequesLibradosyNoCobrados",
                table: "DocumentacionMensualCasinos",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "CuentasAPagar",
                table: "DocumentacionMensualCasinos",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "DepositosNoContabilizados",
                table: "DocumentacionMensualCasinos",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "IngresosProporcionales",
                table: "DocumentacionMensualCasinos",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "LibroBanco",
                table: "DocumentacionMensualCasinos",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Tabulado",
                table: "DocumentacionMensualCasinos",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Acta",
                table: "DocumentacionMensualCasinos");

            migrationBuilder.DropColumn(
                name: "ChequesLibradosyNoCobrados",
                table: "DocumentacionMensualCasinos");

            migrationBuilder.DropColumn(
                name: "CuentasAPagar",
                table: "DocumentacionMensualCasinos");

            migrationBuilder.DropColumn(
                name: "DepositosNoContabilizados",
                table: "DocumentacionMensualCasinos");

            migrationBuilder.DropColumn(
                name: "IngresosProporcionales",
                table: "DocumentacionMensualCasinos");

            migrationBuilder.DropColumn(
                name: "LibroBanco",
                table: "DocumentacionMensualCasinos");

            migrationBuilder.DropColumn(
                name: "Tabulado",
                table: "DocumentacionMensualCasinos");
        }
    }
}
