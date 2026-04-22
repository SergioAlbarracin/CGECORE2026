using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig206 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo10DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo11DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo12DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo13DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo14DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo3DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo4DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo5DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo6DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo7DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo8DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo9DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Anexo10DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo11DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo12DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo13DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo14DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo3DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo4DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo5DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo6DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo7DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo8DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo9DGAF",
                table: "LiquidacionesMensuales");
        }
    }
}
