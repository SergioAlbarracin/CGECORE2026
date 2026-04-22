using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig440 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "CertificadoEfectivizacionTraslado",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UsuarioBajaId",
                table: "CertificadoEfectivizacionTraslado",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CertificadoEfectivizacionTraslado_UsuarioBajaId",
                table: "CertificadoEfectivizacionTraslado",
                column: "UsuarioBajaId");

            migrationBuilder.AddForeignKey(
                name: "FK_CertificadoEfectivizacionTraslado_Personas_UsuarioBajaId",
                table: "CertificadoEfectivizacionTraslado",
                column: "UsuarioBajaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CertificadoEfectivizacionTraslado_Personas_UsuarioBajaId",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropIndex(
                name: "IX_CertificadoEfectivizacionTraslado_UsuarioBajaId",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropColumn(
                name: "UsuarioBajaId",
                table: "CertificadoEfectivizacionTraslado");
        }
    }
}
