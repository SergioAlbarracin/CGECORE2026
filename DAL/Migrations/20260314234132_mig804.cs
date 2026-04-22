using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig804 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "CertificadosLibreDeuda",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DocumentosValidacion",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Observaciones = table.Column<string>(nullable: true),
                    Fecha = table.Column<DateTime>(nullable: true),
                    ValidadoIA = table.Column<DateTime>(nullable: true),
                    ValidadoPersona = table.Column<DateTime>(nullable: true),
                    DocumentoEsidif = table.Column<byte[]>(nullable: true),
                    DocumentacionRespaldatoria = table.Column<byte[]>(nullable: true),
                    SAFId = table.Column<int>(nullable: true),
                    PersonaId = table.Column<long>(nullable: true),
                    Baja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentosValidacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentosValidacion_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentosValidacion_SAF_SAFId",
                        column: x => x.SAFId,
                        principalTable: "SAF",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosValidacion_PersonaId",
                table: "DocumentosValidacion",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosValidacion_SAFId",
                table: "DocumentosValidacion",
                column: "SAFId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DocumentosValidacion");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "CertificadosLibreDeuda");
        }
    }
}
