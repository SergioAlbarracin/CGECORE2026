using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig777 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "QRFirma",
                table: "ContratosAlquiler",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Token",
                table: "ContratosAlquiler",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QRFirma",
                table: "ContratosAlquiler");

            migrationBuilder.DropColumn(
                name: "Token",
                table: "ContratosAlquiler");
        }
    }
}
