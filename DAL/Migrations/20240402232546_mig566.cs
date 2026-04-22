using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig566 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QRFirma",
                table: "DescuentosMensualesRenglones");

            migrationBuilder.AddColumn<byte[]>(
                name: "QRFirma",
                table: "DescuentosMensuales",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QRFirma",
                table: "DescuentosMensuales");

            migrationBuilder.AddColumn<byte[]>(
                name: "QRFirma",
                table: "DescuentosMensualesRenglones",
                nullable: true);
        }
    }
}
