using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig214 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NivelesAlquileres",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NivelesAlquileres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContratosAlquiler",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    PersonaId = table.Column<long>(nullable: true),
                    Fecha = table.Column<DateTime>(nullable: false),
                    Locador = table.Column<string>(nullable: true),
                    CUIT = table.Column<string>(nullable: true),
                    Inmueble = table.Column<string>(nullable: true),
                    ValorMensual = table.Column<decimal>(nullable: false),
                    Desde = table.Column<DateTime>(nullable: false),
                    Hasta = table.Column<DateTime>(nullable: false),
                    Contrato = table.Column<byte[]>(nullable: true),
                    Resolucion = table.Column<byte[]>(nullable: true),
                    MensajeMilitar = table.Column<byte[]>(nullable: true),
                    NumeroMensajeMilitar = table.Column<string>(nullable: true),
                    MensajeMilitarDesde = table.Column<DateTime>(nullable: false),
                    MensajeMilitarHasta = table.Column<DateTime>(nullable: false),
                    NivelId = table.Column<int>(nullable: true),
                    QR = table.Column<byte[]>(nullable: true),
                    Baja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContratosAlquiler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContratosAlquiler_NivelesAlquileres_NivelId",
                        column: x => x.NivelId,
                        principalTable: "NivelesAlquileres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContratosAlquiler_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RecibosAlquiler",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ContratoId = table.Column<int>(nullable: true),
                    PeriodoId = table.Column<int>(nullable: true),
                    PagadoId = table.Column<int>(nullable: true),
                    Observaciones = table.Column<string>(nullable: true),
                    NumeroComprobante = table.Column<string>(nullable: true),
                    ImporteComprobante = table.Column<decimal>(nullable: false),
                    Recibo = table.Column<byte[]>(nullable: true),
                    Importe = table.Column<decimal>(nullable: false),
                    ImporteMaximo = table.Column<decimal>(nullable: false),
                    NivelId = table.Column<int>(nullable: true),
                    UnidadId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecibosAlquiler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecibosAlquiler_ContratosAlquiler_ContratoId",
                        column: x => x.ContratoId,
                        principalTable: "ContratosAlquiler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RecibosAlquiler_NivelesAlquileres_NivelId",
                        column: x => x.NivelId,
                        principalTable: "NivelesAlquileres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RecibosAlquiler_LiquidacionesMensuales_PagadoId",
                        column: x => x.PagadoId,
                        principalTable: "LiquidacionesMensuales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RecibosAlquiler_LiquidacionesMensuales_PeriodoId",
                        column: x => x.PeriodoId,
                        principalTable: "LiquidacionesMensuales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RecibosAlquiler_Unidades_UnidadId",
                        column: x => x.UnidadId,
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContratosAlquiler_NivelId",
                table: "ContratosAlquiler",
                column: "NivelId");

            migrationBuilder.CreateIndex(
                name: "IX_ContratosAlquiler_PersonaId",
                table: "ContratosAlquiler",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_RecibosAlquiler_ContratoId",
                table: "RecibosAlquiler",
                column: "ContratoId");

            migrationBuilder.CreateIndex(
                name: "IX_RecibosAlquiler_NivelId",
                table: "RecibosAlquiler",
                column: "NivelId");

            migrationBuilder.CreateIndex(
                name: "IX_RecibosAlquiler_PagadoId",
                table: "RecibosAlquiler",
                column: "PagadoId");

            migrationBuilder.CreateIndex(
                name: "IX_RecibosAlquiler_PeriodoId",
                table: "RecibosAlquiler",
                column: "PeriodoId");

            migrationBuilder.CreateIndex(
                name: "IX_RecibosAlquiler_UnidadId",
                table: "RecibosAlquiler",
                column: "UnidadId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RecibosAlquiler");

            migrationBuilder.DropTable(
                name: "ContratosAlquiler");

            migrationBuilder.DropTable(
                name: "NivelesAlquileres");
        }
    }
}
