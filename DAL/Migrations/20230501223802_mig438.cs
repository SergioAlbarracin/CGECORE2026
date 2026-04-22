using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig438 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Aprobado",
                table: "DocumentosGlobales",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Devuelto",
                table: "DocumentosGlobales",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UsuarioAprobadorId",
                table: "DocumentosGlobales",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CertificadEfectivizacionTrasladoPersonas",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    FamiliarId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CertificadEfectivizacionTrasladoPersonas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CertificadEfectivizacionTrasladoPersonas_Familiares_FamiliarId",
                        column: x => x.FamiliarId,
                        principalTable: "Familiares",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CertificadoEfectivizacionTraslado",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    PersonaId = table.Column<long>(nullable: true),
                    FechaHora = table.Column<DateTime>(nullable: false),
                    LiquidacionId = table.Column<long>(nullable: true),
                    Token = table.Column<string>(nullable: true),
                    QR = table.Column<byte[]>(nullable: true),
                    VehiculoInscripto = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CertificadoEfectivizacionTraslado", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CertificadoEfectivizacionTraslado_LiquidacionesPersonas_LiquidacionId",
                        column: x => x.LiquidacionId,
                        principalTable: "LiquidacionesPersonas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CertificadoEfectivizacionTraslado_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosGlobales_UsuarioAprobadorId",
                table: "DocumentosGlobales",
                column: "UsuarioAprobadorId");

            migrationBuilder.CreateIndex(
                name: "IX_CertificadEfectivizacionTrasladoPersonas_FamiliarId",
                table: "CertificadEfectivizacionTrasladoPersonas",
                column: "FamiliarId");

            migrationBuilder.CreateIndex(
                name: "IX_CertificadoEfectivizacionTraslado_LiquidacionId",
                table: "CertificadoEfectivizacionTraslado",
                column: "LiquidacionId");

            migrationBuilder.CreateIndex(
                name: "IX_CertificadoEfectivizacionTraslado_PersonaId",
                table: "CertificadoEfectivizacionTraslado",
                column: "PersonaId");

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentosGlobales_Personas_UsuarioAprobadorId",
                table: "DocumentosGlobales",
                column: "UsuarioAprobadorId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DocumentosGlobales_Personas_UsuarioAprobadorId",
                table: "DocumentosGlobales");

            migrationBuilder.DropTable(
                name: "CertificadEfectivizacionTrasladoPersonas");

            migrationBuilder.DropTable(
                name: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropIndex(
                name: "IX_DocumentosGlobales_UsuarioAprobadorId",
                table: "DocumentosGlobales");

            migrationBuilder.DropColumn(
                name: "Aprobado",
                table: "DocumentosGlobales");

            migrationBuilder.DropColumn(
                name: "Devuelto",
                table: "DocumentosGlobales");

            migrationBuilder.DropColumn(
                name: "UsuarioAprobadorId",
                table: "DocumentosGlobales");
        }
    }
}
