using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig354 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DocumentosGlobales",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    LiquidacionId = table.Column<int>(nullable: true),
                    UsuarioActualizadorId = table.Column<long>(nullable: true),
                    ULHId = table.Column<int>(nullable: true),
                    Observaciones = table.Column<string>(nullable: true),
                    Binario = table.Column<byte[]>(nullable: true),
                    FechaHora = table.Column<DateTime>(nullable: false),
                    Baja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentosGlobales", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentosGlobales_LiquidacionesMensuales_LiquidacionId",
                        column: x => x.LiquidacionId,
                        principalTable: "LiquidacionesMensuales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentosGlobales_ULH_ULHId",
                        column: x => x.ULHId,
                        principalTable: "ULH",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentosGlobales_Personas_UsuarioActualizadorId",
                        column: x => x.UsuarioActualizadorId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosGlobales_LiquidacionId",
                table: "DocumentosGlobales",
                column: "LiquidacionId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosGlobales_ULHId",
                table: "DocumentosGlobales",
                column: "ULHId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosGlobales_UsuarioActualizadorId",
                table: "DocumentosGlobales",
                column: "UsuarioActualizadorId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DocumentosGlobales");
        }
    }
}
