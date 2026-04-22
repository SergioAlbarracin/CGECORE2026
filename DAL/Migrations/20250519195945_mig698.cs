using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig698 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Anulado",
                table: "CertificacionesGanancias");

            migrationBuilder.AddColumn<DateTime>(
                name: "Fechabaja",
                table: "CertificacionesGanancias",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Fechabaja",
                table: "CertificacionesGanancias");

            migrationBuilder.AddColumn<DateTime>(
                name: "Anulado",
                table: "CertificacionesGanancias",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
