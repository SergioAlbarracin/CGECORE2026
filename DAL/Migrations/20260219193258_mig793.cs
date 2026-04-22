using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig793 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CertificadosLibreDeuda",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    PersonaId = table.Column<long>(nullable: true),
                    Fecha = table.Column<DateTime>(nullable: false),
                    Observaciones = table.Column<string>(nullable: true),
                    UsuarioId = table.Column<long>(nullable: true),
                    Binario = table.Column<byte[]>(nullable: true),
                    Token = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CertificadosLibreDeuda", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CertificadosLibreDeuda_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CertificadosLibreDeuda_Personas_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CertificadosLibreDeudaRenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CabeceraId = table.Column<int>(nullable: true),
                    Concepto = table.Column<string>(nullable: true),
                    Importe = table.Column<decimal>(nullable: false),
                    Observaciones = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CertificadosLibreDeudaRenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CertificadosLibreDeudaRenglones_CertificadosLibreDeuda_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "CertificadosLibreDeuda",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CertificadosLibreDeuda_PersonaId",
                table: "CertificadosLibreDeuda",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_CertificadosLibreDeuda_UsuarioId",
                table: "CertificadosLibreDeuda",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_CertificadosLibreDeudaRenglones_CabeceraId",
                table: "CertificadosLibreDeudaRenglones",
                column: "CabeceraId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CertificadosLibreDeudaRenglones");

            migrationBuilder.DropTable(
                name: "CertificadosLibreDeuda");
        }
    }
}
