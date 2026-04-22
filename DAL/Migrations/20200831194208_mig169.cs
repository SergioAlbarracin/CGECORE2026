using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig169 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DocumentacionRespaldatoria1",
                table: "ViaticosCabecera");

            migrationBuilder.DropColumn(
                name: "DocumentacionRespaldatoria2",
                table: "ViaticosCabecera");

            migrationBuilder.CreateTable(
                name: "TipoDocumentoViatico",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoDocumentoViatico", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ViaticosDocumentos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TokenDocumento = table.Column<string>(nullable: true),
                    Descripcion = table.Column<string>(nullable: true),
                    Binario = table.Column<byte[]>(nullable: true),
                    TipoId = table.Column<int>(nullable: true),
                    ViaticosCabeceraId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ViaticosDocumentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ViaticosDocumentos_TipoDocumentoViatico_TipoId",
                        column: x => x.TipoId,
                        principalTable: "TipoDocumentoViatico",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ViaticosDocumentos_ViaticosCabecera_ViaticosCabeceraId",
                        column: x => x.ViaticosCabeceraId,
                        principalTable: "ViaticosCabecera",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ViaticosDocumentos_TipoId",
                table: "ViaticosDocumentos",
                column: "TipoId");

            migrationBuilder.CreateIndex(
                name: "IX_ViaticosDocumentos_ViaticosCabeceraId",
                table: "ViaticosDocumentos",
                column: "ViaticosCabeceraId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ViaticosDocumentos");

            migrationBuilder.DropTable(
                name: "TipoDocumentoViatico");

            migrationBuilder.AddColumn<byte[]>(
                name: "DocumentacionRespaldatoria1",
                table: "ViaticosCabecera",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "DocumentacionRespaldatoria2",
                table: "ViaticosCabecera",
                nullable: true);
        }
    }
}
