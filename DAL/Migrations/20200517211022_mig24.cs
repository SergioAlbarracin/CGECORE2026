using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig24 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoriaId",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Escalafon",
                table: "Personas",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Categorias",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    Abreviatura = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categorias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FuentesFinanciamiento",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FuentesFinanciamiento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposPagos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposPagos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposViaticos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposViaticos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Destinos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    TipoId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Destinos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Destinos_TiposViaticos_TipoId",
                        column: x => x.TipoId,
                        principalTable: "TiposViaticos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ViaticosCabecera",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Fecha = table.Column<DateTime>(nullable: false),
                    Destino = table.Column<string>(nullable: true),
                    OrdenadaPor = table.Column<string>(nullable: true),
                    OrdenadaEn = table.Column<string>(nullable: true),
                    OrdenadaNumero = table.Column<string>(nullable: true),
                    Motivo = table.Column<string>(nullable: true),
                    Alojamiento = table.Column<string>(nullable: true),
                    TipoViaticoId = table.Column<int>(nullable: true),
                    FuenteFinanciamientoId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ViaticosCabecera", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ViaticosCabecera_FuentesFinanciamiento_FuenteFinanciamientoId",
                        column: x => x.FuenteFinanciamientoId,
                        principalTable: "FuentesFinanciamiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ViaticosCabecera_TiposViaticos_TipoViaticoId",
                        column: x => x.TipoViaticoId,
                        principalTable: "TiposViaticos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ViaticosRenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ViaticoCabeceraId = table.Column<int>(nullable: true),
                    PersonaId = table.Column<long>(nullable: true),
                    Fecha = table.Column<DateTime>(nullable: false),
                    IdaDesde = table.Column<DateTime>(nullable: false),
                    IdaHasta = table.Column<DateTime>(nullable: false),
                    VueltaDesde = table.Column<DateTime>(nullable: false),
                    VueltaHasta = table.Column<DateTime>(nullable: false),
                    PermanenciaDesde = table.Column<DateTime>(nullable: false),
                    PermanenciaHasta = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ViaticosRenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ViaticosRenglones_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ViaticosRenglones_ViaticosCabecera_ViaticoCabeceraId",
                        column: x => x.ViaticoCabeceraId,
                        principalTable: "ViaticosCabecera",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Personas_CategoriaId",
                table: "Personas",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Destinos_TipoId",
                table: "Destinos",
                column: "TipoId");

            migrationBuilder.CreateIndex(
                name: "IX_ViaticosCabecera_FuenteFinanciamientoId",
                table: "ViaticosCabecera",
                column: "FuenteFinanciamientoId");

            migrationBuilder.CreateIndex(
                name: "IX_ViaticosCabecera_TipoViaticoId",
                table: "ViaticosCabecera",
                column: "TipoViaticoId");

            migrationBuilder.CreateIndex(
                name: "IX_ViaticosRenglones_PersonaId",
                table: "ViaticosRenglones",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_ViaticosRenglones_ViaticoCabeceraId",
                table: "ViaticosRenglones",
                column: "ViaticoCabeceraId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_Categorias_CategoriaId",
                table: "Personas",
                column: "CategoriaId",
                principalTable: "Categorias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_Categorias_CategoriaId",
                table: "Personas");

            migrationBuilder.DropTable(
                name: "Categorias");

            migrationBuilder.DropTable(
                name: "Destinos");

            migrationBuilder.DropTable(
                name: "TiposPagos");

            migrationBuilder.DropTable(
                name: "ViaticosRenglones");

            migrationBuilder.DropTable(
                name: "ViaticosCabecera");

            migrationBuilder.DropTable(
                name: "FuentesFinanciamiento");

            migrationBuilder.DropTable(
                name: "TiposViaticos");

            migrationBuilder.DropIndex(
                name: "IX_Personas_CategoriaId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "CategoriaId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "Escalafon",
                table: "Personas");
        }
    }
}
