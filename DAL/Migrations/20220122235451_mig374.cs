using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig374 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Token",
                table: "LiquidacionesMensuales",
                newName: "TokenDPTO");

            migrationBuilder.AddColumn<byte[]>(
                name: "QRDGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "QRDPTO",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TokenDGAF",
                table: "LiquidacionesMensuales",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QRDGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "QRDPTO",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "TokenDGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.RenameColumn(
                name: "TokenDPTO",
                table: "LiquidacionesMensuales",
                newName: "Token");
        }
    }
}
