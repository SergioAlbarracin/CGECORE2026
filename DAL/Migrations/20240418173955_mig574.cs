using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig574 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "EnviadoCGE",
                table: "CertificadoEfectivizacionTraslado",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "EnviadoCGEPorId",
                table: "CertificadoEfectivizacionTraslado",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CertificadoEfectivizacionTraslado_EnviadoCGEPorId",
                table: "CertificadoEfectivizacionTraslado",
                column: "EnviadoCGEPorId");

            migrationBuilder.AddForeignKey(
                name: "FK_CertificadoEfectivizacionTraslado_Personas_EnviadoCGEPorId",
                table: "CertificadoEfectivizacionTraslado",
                column: "EnviadoCGEPorId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CertificadoEfectivizacionTraslado_Personas_EnviadoCGEPorId",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropIndex(
                name: "IX_CertificadoEfectivizacionTraslado_EnviadoCGEPorId",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropColumn(
                name: "EnviadoCGE",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropColumn(
                name: "EnviadoCGEPorId",
                table: "CertificadoEfectivizacionTraslado");
        }
    }
}
