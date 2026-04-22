using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig424 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EscalasIncapacidades",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    Desde = table.Column<decimal>(nullable: false),
                    Hasta = table.Column<decimal>(nullable: false),
                    Porcentaje = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EscalasIncapacidades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposLiquidacionesVarias",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposLiquidacionesVarias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LiquidacionesVarias",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Fecha = table.Column<DateTime>(nullable: false),
                    TipoId = table.Column<int>(nullable: true),
                    PersonaId = table.Column<long>(nullable: true),
                    CausanteDNI = table.Column<long>(nullable: false),
                    CausanteApellido = table.Column<string>(nullable: true),
                    CausanteNombres = table.Column<string>(nullable: true),
                    UnidadId = table.Column<int>(nullable: true),
                    Imputacion = table.Column<string>(nullable: true),
                    Expediente = table.Column<string>(nullable: true),
                    Antiguedad = table.Column<string>(nullable: true),
                    CodigoUnidadSLU = table.Column<string>(nullable: true),
                    BeneficiarioApellido = table.Column<string>(nullable: true),
                    BeneficiarioNombres = table.Column<string>(nullable: true),
                    Domicilio = table.Column<string>(nullable: true),
                    Localidad = table.Column<string>(nullable: true),
                    ProvinciaId = table.Column<int>(nullable: true),
                    Representado = table.Column<string>(nullable: true),
                    Observaciones = table.Column<string>(nullable: true),
                    LiquidacionReferencia = table.Column<string>(nullable: true),
                    EscalaIncapacidadId = table.Column<int>(nullable: true),
                    ValorTenienteGeneral = table.Column<decimal>(nullable: false),
                    CoeficienteAplicado = table.Column<decimal>(nullable: false),
                    ImporteLiquidado = table.Column<decimal>(nullable: false),
                    ImporteLetras = table.Column<string>(nullable: true),
                    Token = table.Column<string>(nullable: true),
                    UsuarioCargaId = table.Column<long>(nullable: true),
                    Baja = table.Column<DateTime>(nullable: true),
                    UsuarioBajaId = table.Column<long>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiquidacionesVarias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LiquidacionesVarias_EscalasIncapacidades_EscalaIncapacidadId",
                        column: x => x.EscalaIncapacidadId,
                        principalTable: "EscalasIncapacidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiquidacionesVarias_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiquidacionesVarias_Provincias_ProvinciaId",
                        column: x => x.ProvinciaId,
                        principalTable: "Provincias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiquidacionesVarias_TiposLiquidacionesVarias_TipoId",
                        column: x => x.TipoId,
                        principalTable: "TiposLiquidacionesVarias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiquidacionesVarias_Unidades_UnidadId",
                        column: x => x.UnidadId,
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiquidacionesVarias_Personas_UsuarioBajaId",
                        column: x => x.UsuarioBajaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiquidacionesVarias_Personas_UsuarioCargaId",
                        column: x => x.UsuarioCargaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesVarias_EscalaIncapacidadId",
                table: "LiquidacionesVarias",
                column: "EscalaIncapacidadId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesVarias_PersonaId",
                table: "LiquidacionesVarias",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesVarias_ProvinciaId",
                table: "LiquidacionesVarias",
                column: "ProvinciaId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesVarias_TipoId",
                table: "LiquidacionesVarias",
                column: "TipoId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesVarias_UnidadId",
                table: "LiquidacionesVarias",
                column: "UnidadId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesVarias_UsuarioBajaId",
                table: "LiquidacionesVarias",
                column: "UsuarioBajaId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesVarias_UsuarioCargaId",
                table: "LiquidacionesVarias",
                column: "UsuarioCargaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LiquidacionesVarias");

            migrationBuilder.DropTable(
                name: "EscalasIncapacidades");

            migrationBuilder.DropTable(
                name: "TiposLiquidacionesVarias");
        }
    }
}
