using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig257 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "LiquidaHaberes",
                table: "TiposPersonal",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "ConceptosDeducciones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConceptosDeducciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ParentescosAFIP",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParentescosAFIP", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PresentacionesGananciasEmpleadores",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CabeceraId = table.Column<int>(nullable: true),
                    CUIT = table.Column<long>(nullable: false),
                    Denominacion = table.Column<string>(nullable: true),
                    AgenteRetencion = table.Column<bool>(nullable: false),
                    Mes = table.Column<int>(nullable: false),
                    ObraSocial = table.Column<decimal>(nullable: false),
                    SeguridadSocial = table.Column<decimal>(nullable: false),
                    GananciaBruta = table.Column<decimal>(nullable: false),
                    Sindicato = table.Column<decimal>(nullable: false),
                    RetencionesGanancias = table.Column<decimal>(nullable: false),
                    SAC = table.Column<decimal>(nullable: false),
                    Ajuste = table.Column<decimal>(nullable: false),
                    RetribucionesNoHabituales = table.Column<decimal>(nullable: false),
                    Exento = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PresentacionesGananciasEmpleadores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PresentacionesGananciasEmpleadores_PresentacionesGanancias_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "PresentacionesGanancias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TiposDocumentoAFIP",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposDocumentoAFIP", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PresentacionesGananciasDeducciones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CabeceraId = table.Column<int>(nullable: true),
                    ConceptoId = table.Column<int>(nullable: true),
                    MesInicio = table.Column<int>(nullable: false),
                    MesFinal = table.Column<int>(nullable: false),
                    Importe = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PresentacionesGananciasDeducciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PresentacionesGananciasDeducciones_PresentacionesGanancias_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "PresentacionesGanancias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PresentacionesGananciasDeducciones_ConceptosDeducciones_ConceptoId",
                        column: x => x.ConceptoId,
                        principalTable: "ConceptosDeducciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PresentacionesGananciasFamiliares",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CabeceraId = table.Column<int>(nullable: true),
                    ParentescosId = table.Column<int>(nullable: true),
                    TipoDocumentoId = table.Column<int>(nullable: true),
                    NumeroDocumento = table.Column<int>(nullable: false),
                    Apellido = table.Column<string>(nullable: true),
                    Nombres = table.Column<string>(nullable: true),
                    MesInicio = table.Column<int>(nullable: false),
                    MesFinal = table.Column<int>(nullable: false),
                    Porcentaje = table.Column<decimal>(nullable: false),
                    FechaNacimiento = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PresentacionesGananciasFamiliares", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PresentacionesGananciasFamiliares_PresentacionesGanancias_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "PresentacionesGanancias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PresentacionesGananciasFamiliares_ParentescosAFIP_ParentescosId",
                        column: x => x.ParentescosId,
                        principalTable: "ParentescosAFIP",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PresentacionesGananciasFamiliares_TiposDocumentoAFIP_TipoDocumentoId",
                        column: x => x.TipoDocumentoId,
                        principalTable: "TiposDocumentoAFIP",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PresentacionesGananciasDeducciones_CabeceraId",
                table: "PresentacionesGananciasDeducciones",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_PresentacionesGananciasDeducciones_ConceptoId",
                table: "PresentacionesGananciasDeducciones",
                column: "ConceptoId");

            migrationBuilder.CreateIndex(
                name: "IX_PresentacionesGananciasEmpleadores_CabeceraId",
                table: "PresentacionesGananciasEmpleadores",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_PresentacionesGananciasFamiliares_CabeceraId",
                table: "PresentacionesGananciasFamiliares",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_PresentacionesGananciasFamiliares_ParentescosId",
                table: "PresentacionesGananciasFamiliares",
                column: "ParentescosId");

            migrationBuilder.CreateIndex(
                name: "IX_PresentacionesGananciasFamiliares_TipoDocumentoId",
                table: "PresentacionesGananciasFamiliares",
                column: "TipoDocumentoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PresentacionesGananciasDeducciones");

            migrationBuilder.DropTable(
                name: "PresentacionesGananciasEmpleadores");

            migrationBuilder.DropTable(
                name: "PresentacionesGananciasFamiliares");

            migrationBuilder.DropTable(
                name: "ConceptosDeducciones");

            migrationBuilder.DropTable(
                name: "ParentescosAFIP");

            migrationBuilder.DropTable(
                name: "TiposDocumentoAFIP");

            migrationBuilder.DropColumn(
                name: "LiquidaHaberes",
                table: "TiposPersonal");
        }
    }
}
