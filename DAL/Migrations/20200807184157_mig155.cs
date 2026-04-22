using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig155 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.CreateTable(
                name: "TiposDocumentos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposDocumentos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Documentos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    OrigenId = table.Column<long>(nullable: true),
                    Descripcion = table.Column<string>(nullable: true),
                    FechaHoraOrigen = table.Column<DateTime>(nullable: false),
                    QR = table.Column<byte[]>(nullable: true),
                    Documento = table.Column<byte[]>(nullable: true),
                    TipoDocumentoId = table.Column<int>(nullable: true),
                    Token = table.Column<string>(nullable: true),
                    Baja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Documentos_Personas_OrigenId",
                        column: x => x.OrigenId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Documentos_TiposDocumentos_TipoDocumentoId",
                        column: x => x.TipoDocumentoId,
                        principalTable: "TiposDocumentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DocumentosFirmas",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Solicitada = table.Column<DateTime>(nullable: false),
                    Firmada = table.Column<DateTime>(nullable: true),
                    UATFirmaId = table.Column<int>(nullable: true),
                    SolicitaFirmaId = table.Column<long>(nullable: true),
                    FirmanteId = table.Column<long>(nullable: true),
                    QRFirma = table.Column<byte[]>(nullable: true),
                    TokenFirma = table.Column<string>(nullable: true),
                    DocumentoId = table.Column<int>(nullable: true),
                    Baja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentosFirmas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentosFirmas_Documentos_DocumentoId",
                        column: x => x.DocumentoId,
                        principalTable: "Documentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentosFirmas_Personas_FirmanteId",
                        column: x => x.FirmanteId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentosFirmas_Personas_SolicitaFirmaId",
                        column: x => x.SolicitaFirmaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentosFirmas_UAT_UATFirmaId",
                        column: x => x.UATFirmaId,
                        principalTable: "UAT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Documentos_OrigenId",
                table: "Documentos",
                column: "OrigenId");

            migrationBuilder.CreateIndex(
                name: "IX_Documentos_TipoDocumentoId",
                table: "Documentos",
                column: "TipoDocumentoId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosFirmas_DocumentoId",
                table: "DocumentosFirmas",
                column: "DocumentoId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosFirmas_FirmanteId",
                table: "DocumentosFirmas",
                column: "FirmanteId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosFirmas_SolicitaFirmaId",
                table: "DocumentosFirmas",
                column: "SolicitaFirmaId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosFirmas_UATFirmaId",
                table: "DocumentosFirmas",
                column: "UATFirmaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DocumentosFirmas");

            migrationBuilder.DropTable(
                name: "Documentos");

            migrationBuilder.DropTable(
                name: "TiposDocumentos");

        }
    }
}
