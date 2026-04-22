using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig792 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "QRAutorizador",
                table: "ContratosAlquiler",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "QRFirmaAutorizado",
                table: "ContratosAlquiler",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TokenAutorizador",
                table: "ContratosAlquiler",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QRAutorizador",
                table: "ContratosAlquiler");

            migrationBuilder.DropColumn(
                name: "QRFirmaAutorizado",
                table: "ContratosAlquiler");

            migrationBuilder.DropColumn(
                name: "TokenAutorizador",
                table: "ContratosAlquiler");
        }
    }
}
