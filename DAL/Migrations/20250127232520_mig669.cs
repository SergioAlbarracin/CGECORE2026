using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig669 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CertificadoEfectivizacionTraslado_Personas_UsuarioRechazaId",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.RenameColumn(
                name: "UsuarioRechazaId",
                table: "CertificadoEfectivizacionTraslado",
                newName: "UsuarioRechazaApruebaId");

            migrationBuilder.RenameIndex(
                name: "IX_CertificadoEfectivizacionTraslado_UsuarioRechazaId",
                table: "CertificadoEfectivizacionTraslado",
                newName: "IX_CertificadoEfectivizacionTraslado_UsuarioRechazaApruebaId");

            migrationBuilder.AddColumn<int>(
                name: "EstadoCETId",
                table: "LiquidacionesPersonas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Aprobado",
                table: "CertificadoEfectivizacionTraslado",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AprobadoCargp",
                table: "CertificadoEfectivizacionTraslado",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EstadoCETId",
                table: "CertificadoEfectivizacionTraslado",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EstadosCET",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosCET", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesPersonas_EstadoCETId",
                table: "LiquidacionesPersonas",
                column: "EstadoCETId");

            migrationBuilder.CreateIndex(
                name: "IX_CertificadoEfectivizacionTraslado_EstadoCETId",
                table: "CertificadoEfectivizacionTraslado",
                column: "EstadoCETId");

            migrationBuilder.AddForeignKey(
                name: "FK_CertificadoEfectivizacionTraslado_EstadosCET_EstadoCETId",
                table: "CertificadoEfectivizacionTraslado",
                column: "EstadoCETId",
                principalTable: "EstadosCET",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CertificadoEfectivizacionTraslado_Personas_UsuarioRechazaApruebaId",
                table: "CertificadoEfectivizacionTraslado",
                column: "UsuarioRechazaApruebaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesPersonas_EstadosCET_EstadoCETId",
                table: "LiquidacionesPersonas",
                column: "EstadoCETId",
                principalTable: "EstadosCET",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CertificadoEfectivizacionTraslado_EstadosCET_EstadoCETId",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropForeignKey(
                name: "FK_CertificadoEfectivizacionTraslado_Personas_UsuarioRechazaApruebaId",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesPersonas_EstadosCET_EstadoCETId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropTable(
                name: "EstadosCET");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesPersonas_EstadoCETId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropIndex(
                name: "IX_CertificadoEfectivizacionTraslado_EstadoCETId",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropColumn(
                name: "EstadoCETId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "Aprobado",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropColumn(
                name: "AprobadoCargp",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropColumn(
                name: "EstadoCETId",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.RenameColumn(
                name: "UsuarioRechazaApruebaId",
                table: "CertificadoEfectivizacionTraslado",
                newName: "UsuarioRechazaId");

            migrationBuilder.RenameIndex(
                name: "IX_CertificadoEfectivizacionTraslado_UsuarioRechazaApruebaId",
                table: "CertificadoEfectivizacionTraslado",
                newName: "IX_CertificadoEfectivizacionTraslado_UsuarioRechazaId");

            migrationBuilder.AddForeignKey(
                name: "FK_CertificadoEfectivizacionTraslado_Personas_UsuarioRechazaId",
                table: "CertificadoEfectivizacionTraslado",
                column: "UsuarioRechazaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
