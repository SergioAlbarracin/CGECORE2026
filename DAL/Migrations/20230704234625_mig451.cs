using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig451 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "QRDGP",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TokenDGP",
                table: "LiquidacionesMensuales",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QRDGP",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "TokenDGP",
                table: "LiquidacionesMensuales");
        }
    }
}
