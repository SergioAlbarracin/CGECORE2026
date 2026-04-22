using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig637 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MotivoRechazo",
                table: "CertificadoEfectivizacionTraslado",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Rechazado",
                table: "CertificadoEfectivizacionTraslado",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MotivoRechazo",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropColumn(
                name: "Rechazado",
                table: "CertificadoEfectivizacionTraslado");
        }
    }
}
