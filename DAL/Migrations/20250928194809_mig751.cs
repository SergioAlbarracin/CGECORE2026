using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig751 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EjemplarDNI",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EmisionDNI",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "FotoDNI",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroTramiteDNI",
                table: "Personas",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EjemplarDNI",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "EmisionDNI",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "FotoDNI",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "NumeroTramiteDNI",
                table: "Personas");
        }
    }
}
