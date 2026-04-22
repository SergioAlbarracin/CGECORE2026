using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig383 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "QROrganismos",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TokenOrganismos",
                table: "LiquidacionesMensuales",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QROrganismos",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "TokenOrganismos",
                table: "LiquidacionesMensuales");
        }
    }
}
