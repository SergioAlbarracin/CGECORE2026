using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig758 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DocumentacionMensualCasinos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    LiquidacionesId = table.Column<int>(nullable: true),
                    EntidadId = table.Column<int>(nullable: true),
                    Token = table.Column<string>(nullable: true),
                    FechaSubida = table.Column<DateTime>(nullable: true),
                    Enviado = table.Column<DateTime>(nullable: true),
                    Rendicion = table.Column<byte[]>(nullable: true),
                    UsuarioEnviaId = table.Column<long>(nullable: true),
                    UsuarioCargaId = table.Column<long>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentacionMensualCasinos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentacionMensualCasinos_Entidades_EntidadId",
                        column: x => x.EntidadId,
                        principalTable: "Entidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentacionMensualCasinos_LiquidacionesMensuales_LiquidacionesId",
                        column: x => x.LiquidacionesId,
                        principalTable: "LiquidacionesMensuales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentacionMensualCasinos_Personas_UsuarioCargaId",
                        column: x => x.UsuarioCargaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentacionMensualCasinos_Personas_UsuarioEnviaId",
                        column: x => x.UsuarioEnviaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DocumentacionMensualCasinos_EntidadId",
                table: "DocumentacionMensualCasinos",
                column: "EntidadId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentacionMensualCasinos_LiquidacionesId",
                table: "DocumentacionMensualCasinos",
                column: "LiquidacionesId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentacionMensualCasinos_UsuarioCargaId",
                table: "DocumentacionMensualCasinos",
                column: "UsuarioCargaId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentacionMensualCasinos_UsuarioEnviaId",
                table: "DocumentacionMensualCasinos",
                column: "UsuarioEnviaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DocumentacionMensualCasinos");
        }
    }
}
