using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig739 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PersonasContratosAlquiler",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    FechaHora = table.Column<DateTime>(nullable: false),
                    FechaBaja = table.Column<DateTime>(nullable: true),
                    FechaDesde = table.Column<DateTime>(nullable: true),
                    FechaHasta = table.Column<DateTime>(nullable: true),
                    PersonaId = table.Column<long>(nullable: true),
                    Aprobado = table.Column<DateTime>(nullable: true),
                    Rechazado = table.Column<DateTime>(nullable: true),
                    MotivoRechazo = table.Column<string>(nullable: true),
                    AprobadorId = table.Column<long>(nullable: true),
                    Contrato1raHoja = table.Column<byte[]>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonasContratosAlquiler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonasContratosAlquiler_Personas_AprobadorId",
                        column: x => x.AprobadorId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasContratosAlquiler_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PersonasRecibosAlquiler",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    FechaHora = table.Column<DateTime>(nullable: false),
                    Periodo = table.Column<DateTime>(nullable: false),
                    FechaRecibo = table.Column<DateTime>(nullable: false),
                    ContratoId = table.Column<int>(nullable: true),
                    Aprobado = table.Column<DateTime>(nullable: true),
                    Rechazado = table.Column<DateTime>(nullable: true),
                    MotivoRechazo = table.Column<string>(nullable: true),
                    AprobadorId = table.Column<long>(nullable: true),
                    Recibo = table.Column<byte[]>(nullable: true),
                    LiquidadoId = table.Column<long>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonasRecibosAlquiler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonasRecibosAlquiler_Personas_AprobadorId",
                        column: x => x.AprobadorId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasRecibosAlquiler_PersonasContratosAlquiler_ContratoId",
                        column: x => x.ContratoId,
                        principalTable: "PersonasContratosAlquiler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasRecibosAlquiler_LiquidacionesRenglones_LiquidadoId",
                        column: x => x.LiquidadoId,
                        principalTable: "LiquidacionesRenglones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonasContratosAlquiler_AprobadorId",
                table: "PersonasContratosAlquiler",
                column: "AprobadorId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasContratosAlquiler_PersonaId",
                table: "PersonasContratosAlquiler",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasRecibosAlquiler_AprobadorId",
                table: "PersonasRecibosAlquiler",
                column: "AprobadorId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasRecibosAlquiler_ContratoId",
                table: "PersonasRecibosAlquiler",
                column: "ContratoId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasRecibosAlquiler_LiquidadoId",
                table: "PersonasRecibosAlquiler",
                column: "LiquidadoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PersonasRecibosAlquiler");

            migrationBuilder.DropTable(
                name: "PersonasContratosAlquiler");
        }
    }
}
