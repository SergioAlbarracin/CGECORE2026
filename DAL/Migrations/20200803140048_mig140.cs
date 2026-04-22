using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig140 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Certificado",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "IpCertificado",
                table: "LiquidacionesPersonas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UltimaConsulta",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "TipoPuesto",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoPuesto", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposAccesos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposAccesos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Puestos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    UnidadId = table.Column<int>(nullable: true),
                    TipoId = table.Column<int>(nullable: true),
                    Coordenadas = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Puestos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Puestos_TipoPuesto_TipoId",
                        column: x => x.TipoId,
                        principalTable: "TipoPuesto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Puestos_Unidades_UnidadId",
                        column: x => x.UnidadId,
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Accesos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    PersonaId = table.Column<long>(nullable: true),
                    PuestoId = table.Column<int>(nullable: true),
                    TipoAccesoId = table.Column<int>(nullable: true),
                    Coordenadas = table.Column<string>(nullable: true),
                    ValidadoPorGPS = table.Column<bool>(nullable: false),
                    FechaHora = table.Column<DateTime>(nullable: false),
                    Observaciones = table.Column<string>(nullable: true),
                    UATPuestoId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accesos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Accesos_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Accesos_Puestos_PuestoId",
                        column: x => x.PuestoId,
                        principalTable: "Puestos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Accesos_TiposAccesos_TipoAccesoId",
                        column: x => x.TipoAccesoId,
                        principalTable: "TiposAccesos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Accesos_UAT_UATPuestoId",
                        column: x => x.UATPuestoId,
                        principalTable: "UAT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PuestosCodigos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    PuestoId = table.Column<int>(nullable: true),
                    ValidoDesde = table.Column<DateTime>(nullable: false),
                    ValidoHasta = table.Column<DateTime>(nullable: false),
                    HashQR = table.Column<string>(nullable: true),
                    Imagen = table.Column<byte[]>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PuestosCodigos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PuestosCodigos_Puestos_PuestoId",
                        column: x => x.PuestoId,
                        principalTable: "Puestos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Accesos_PersonaId",
                table: "Accesos",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_Accesos_PuestoId",
                table: "Accesos",
                column: "PuestoId");

            migrationBuilder.CreateIndex(
                name: "IX_Accesos_TipoAccesoId",
                table: "Accesos",
                column: "TipoAccesoId");

            migrationBuilder.CreateIndex(
                name: "IX_Accesos_UATPuestoId",
                table: "Accesos",
                column: "UATPuestoId");

            migrationBuilder.CreateIndex(
                name: "IX_Puestos_TipoId",
                table: "Puestos",
                column: "TipoId");

            migrationBuilder.CreateIndex(
                name: "IX_Puestos_UnidadId",
                table: "Puestos",
                column: "UnidadId");

            migrationBuilder.CreateIndex(
                name: "IX_PuestosCodigos_PuestoId",
                table: "PuestosCodigos",
                column: "PuestoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Accesos");

            migrationBuilder.DropTable(
                name: "PuestosCodigos");

            migrationBuilder.DropTable(
                name: "TiposAccesos");

            migrationBuilder.DropTable(
                name: "Puestos");

            migrationBuilder.DropTable(
                name: "TipoPuesto");

            migrationBuilder.DropColumn(
                name: "Certificado",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "IpCertificado",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "UltimaConsulta",
                table: "LiquidacionesPersonas");
        }
    }
}
