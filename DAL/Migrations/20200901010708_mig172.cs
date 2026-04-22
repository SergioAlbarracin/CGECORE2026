using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig172 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ElevacionViaticosDocumentos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ElevacionCGECabeceraId = table.Column<int>(nullable: true),
                    TokenDocumento = table.Column<string>(nullable: true),
                    Descripcion = table.Column<string>(nullable: true),
                    Planilla = table.Column<string>(nullable: true),
                    NombreArchivo = table.Column<string>(nullable: true),
                    Binario = table.Column<byte[]>(nullable: true),
                    TipoId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ElevacionViaticosDocumentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ElevacionViaticosDocumentos_ElevacionCGEViaticos_ElevacionCGECabeceraId",
                        column: x => x.ElevacionCGECabeceraId,
                        principalTable: "ElevacionCGEViaticos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ElevacionViaticosDocumentos_TipoDocumentoViatico_TipoId",
                        column: x => x.TipoId,
                        principalTable: "TipoDocumentoViatico",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ElevacionViaticosDocumentos_ElevacionCGECabeceraId",
                table: "ElevacionViaticosDocumentos",
                column: "ElevacionCGECabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_ElevacionViaticosDocumentos_TipoId",
                table: "ElevacionViaticosDocumentos",
                column: "TipoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ElevacionViaticosDocumentos");
        }
    }
}
