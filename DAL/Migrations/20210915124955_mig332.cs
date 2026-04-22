using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig332 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ServiciosBasicos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiciosBasicos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Medidores",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    UnidadId = table.Column<int>(nullable: true),
                    TipoServicioBasicoId = table.Column<int>(nullable: true),
                    UnidadMedidaConsumo = table.Column<string>(nullable: true),
                    DiasFrecuenciaFacturacion = table.Column<int>(nullable: false),
                    FechaBaja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Medidores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Medidores_ServiciosBasicos_TipoServicioBasicoId",
                        column: x => x.TipoServicioBasicoId,
                        principalTable: "ServiciosBasicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Medidores_Unidades_UnidadId",
                        column: x => x.UnidadId,
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ComprobantesServiciosBasicos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    MedidorId = table.Column<int>(nullable: true),
                    Consumo = table.Column<decimal>(nullable: false),
                    FechaComprobante = table.Column<DateTime>(nullable: false),
                    FechaRecepcion = table.Column<DateTime>(nullable: false),
                    FechaVencimiento = table.Column<DateTime>(nullable: false),
                    FechaRecepcionSAF = table.Column<DateTime>(nullable: true),
                    FechaCompromiso = table.Column<DateTime>(nullable: true),
                    FechaOrdenPago = table.Column<DateTime>(nullable: true),
                    FechaPagado = table.Column<DateTime>(nullable: true),
                    NumeroODL = table.Column<string>(nullable: true),
                    IngresaComprobanteId = table.Column<long>(nullable: true),
                    RecepcionSAFId = table.Column<long>(nullable: true),
                    Binario = table.Column<byte[]>(nullable: true),
                    QR = table.Column<byte[]>(nullable: true),
                    Token = table.Column<string>(nullable: true),
                    Observaciones = table.Column<string>(nullable: true),
                    RechazoSAF = table.Column<DateTime>(nullable: true),
                    RechazadoPorId = table.Column<long>(nullable: true),
                    ObservacionesRechazo = table.Column<string>(nullable: true),
                    Anulacion = table.Column<DateTime>(nullable: true),
                    UsuarioAnuladorId = table.Column<long>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComprobantesServiciosBasicos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ComprobantesServiciosBasicos_Personas_IngresaComprobanteId",
                        column: x => x.IngresaComprobanteId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ComprobantesServiciosBasicos_Medidores_MedidorId",
                        column: x => x.MedidorId,
                        principalTable: "Medidores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ComprobantesServiciosBasicos_Personas_RecepcionSAFId",
                        column: x => x.RecepcionSAFId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ComprobantesServiciosBasicos_Personas_RechazadoPorId",
                        column: x => x.RechazadoPorId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ComprobantesServiciosBasicos_Personas_UsuarioAnuladorId",
                        column: x => x.UsuarioAnuladorId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ComprobantesServiciosBasicos_IngresaComprobanteId",
                table: "ComprobantesServiciosBasicos",
                column: "IngresaComprobanteId");

            migrationBuilder.CreateIndex(
                name: "IX_ComprobantesServiciosBasicos_MedidorId",
                table: "ComprobantesServiciosBasicos",
                column: "MedidorId");

            migrationBuilder.CreateIndex(
                name: "IX_ComprobantesServiciosBasicos_RecepcionSAFId",
                table: "ComprobantesServiciosBasicos",
                column: "RecepcionSAFId");

            migrationBuilder.CreateIndex(
                name: "IX_ComprobantesServiciosBasicos_RechazadoPorId",
                table: "ComprobantesServiciosBasicos",
                column: "RechazadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_ComprobantesServiciosBasicos_UsuarioAnuladorId",
                table: "ComprobantesServiciosBasicos",
                column: "UsuarioAnuladorId");

            migrationBuilder.CreateIndex(
                name: "IX_Medidores_TipoServicioBasicoId",
                table: "Medidores",
                column: "TipoServicioBasicoId");

            migrationBuilder.CreateIndex(
                name: "IX_Medidores_UnidadId",
                table: "Medidores",
                column: "UnidadId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ComprobantesServiciosBasicos");

            migrationBuilder.DropTable(
                name: "Medidores");

            migrationBuilder.DropTable(
                name: "ServiciosBasicos");
        }
    }
}
