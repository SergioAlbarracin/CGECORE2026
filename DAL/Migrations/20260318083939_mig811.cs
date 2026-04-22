using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig811 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "QRUnificados",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TokenUnificados",
                table: "LiquidacionesMensuales",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QRUnificados",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "TokenUnificados",
                table: "LiquidacionesMensuales");
        }
    }
}
