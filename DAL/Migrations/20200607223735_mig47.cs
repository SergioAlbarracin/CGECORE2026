using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig47 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LiquidacionesMensuales",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    LiquidacionId = table.Column<int>(nullable: false),
                    Nombre = table.Column<string>(nullable: true),
                    FechaCierreSubida = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiquidacionesMensuales", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DescuentosMensuales",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    LiquidacionId = table.Column<int>(nullable: true),
                    EntidadId = table.Column<int>(nullable: true),
                    BinarioSubida = table.Column<byte[]>(nullable: true),
                    UsuarioSubidaId = table.Column<long>(nullable: true),
                    FechaHoraSubida = table.Column<DateTime>(nullable: true),
                    UsuarioAprobacionId = table.Column<long>(nullable: true),
                    FechaHoraAprobacion = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DescuentosMensuales", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DescuentosMensuales_Entidades_EntidadId",
                        column: x => x.EntidadId,
                        principalTable: "Entidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DescuentosMensuales_LiquidacionesMensuales_LiquidacionId",
                        column: x => x.LiquidacionId,
                        principalTable: "LiquidacionesMensuales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DescuentosMensuales_Personas_UsuarioAprobacionId",
                        column: x => x.UsuarioAprobacionId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DescuentosMensuales_Personas_UsuarioSubidaId",
                        column: x => x.UsuarioSubidaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DescuentosMensualesRenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CabeceraId = table.Column<int>(nullable: true),
                    PrestamoId = table.Column<int>(nullable: true),
                    NumeroCuota = table.Column<int>(nullable: false),
                    ImporteCuota = table.Column<decimal>(nullable: false),
                    CuotasRestantes = table.Column<int>(nullable: false),
                    SaldoRestante = table.Column<decimal>(nullable: false),
                    ImporteDescontado = table.Column<decimal>(nullable: false),
                    ImporteRechazado = table.Column<decimal>(nullable: false),
                    Error = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DescuentosMensualesRenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DescuentosMensualesRenglones_DescuentosMensuales_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "DescuentosMensuales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DescuentosMensualesRenglones_Prestamos_PrestamoId",
                        column: x => x.PrestamoId,
                        principalTable: "Prestamos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DescuentosMensuales_EntidadId",
                table: "DescuentosMensuales",
                column: "EntidadId");

            migrationBuilder.CreateIndex(
                name: "IX_DescuentosMensuales_LiquidacionId",
                table: "DescuentosMensuales",
                column: "LiquidacionId");

            migrationBuilder.CreateIndex(
                name: "IX_DescuentosMensuales_UsuarioAprobacionId",
                table: "DescuentosMensuales",
                column: "UsuarioAprobacionId");

            migrationBuilder.CreateIndex(
                name: "IX_DescuentosMensuales_UsuarioSubidaId",
                table: "DescuentosMensuales",
                column: "UsuarioSubidaId");

            migrationBuilder.CreateIndex(
                name: "IX_DescuentosMensualesRenglones_CabeceraId",
                table: "DescuentosMensualesRenglones",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_DescuentosMensualesRenglones_PrestamoId",
                table: "DescuentosMensualesRenglones",
                column: "PrestamoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DescuentosMensualesRenglones");

            migrationBuilder.DropTable(
                name: "DescuentosMensuales");

            migrationBuilder.DropTable(
                name: "LiquidacionesMensuales");
        }
    }
}
