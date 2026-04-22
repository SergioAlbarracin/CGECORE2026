using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig390 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PersonasActualizaciones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    PersonaId = table.Column<long>(nullable: true),
                    LiquidacionId = table.Column<int>(nullable: true),
                    FechaHora = table.Column<DateTime>(nullable: false),
                    Campo = table.Column<string>(nullable: true),
                    UsuarioActualizadorId = table.Column<long>(nullable: true),
                    UsuarioAprobadorId = table.Column<long>(nullable: true),
                    Aprobado = table.Column<DateTime>(nullable: false),
                    Rechazado = table.Column<DateTime>(nullable: false),
                    MotivoRechazo = table.Column<string>(nullable: true),
                    BinarioJustificacion = table.Column<byte[]>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonasActualizaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonasActualizaciones_LiquidacionesMensuales_LiquidacionId",
                        column: x => x.LiquidacionId,
                        principalTable: "LiquidacionesMensuales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasActualizaciones_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasActualizaciones_Personas_UsuarioActualizadorId",
                        column: x => x.UsuarioActualizadorId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasActualizaciones_Personas_UsuarioAprobadorId",
                        column: x => x.UsuarioAprobadorId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonasActualizaciones_LiquidacionId",
                table: "PersonasActualizaciones",
                column: "LiquidacionId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasActualizaciones_PersonaId",
                table: "PersonasActualizaciones",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasActualizaciones_UsuarioActualizadorId",
                table: "PersonasActualizaciones",
                column: "UsuarioActualizadorId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasActualizaciones_UsuarioAprobadorId",
                table: "PersonasActualizaciones",
                column: "UsuarioAprobadorId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PersonasActualizaciones");
        }
    }
}
