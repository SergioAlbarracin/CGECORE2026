using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig27 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "CantidadDias",
                table: "ViaticosRenglones",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Comunicacion",
                table: "ViaticosRenglones",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "IdaPorcentaje",
                table: "ViaticosRenglones",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Importe",
                table: "ViaticosRenglones",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Pasajes",
                table: "ViaticosRenglones",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "PermanenciaPorcentaje",
                table: "ViaticosRenglones",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Seguros",
                table: "ViaticosRenglones",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ValorDia",
                table: "ViaticosRenglones",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "VueltaPorcentaje",
                table: "ViaticosRenglones",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "NivelJerarquicoExteriorId",
                table: "ViaticosCabecera",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "PorcentajeViatico",
                table: "Categorias",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.CreateTable(
                name: "EscalasCabecera",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Desde = table.Column<DateTime>(nullable: false),
                    Hasta = table.Column<DateTime>(nullable: false),
                    ValorReferenciaViatico = table.Column<double>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EscalasCabecera", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NivelesJerarquicosExterior",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NivelesJerarquicosExterior", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EscalasRenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CabeceraId = table.Column<int>(nullable: true),
                    CategoriaId = table.Column<int>(nullable: true),
                    PorcentajeHaberReferencia = table.Column<double>(nullable: false),
                    ValorElecciones = table.Column<double>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EscalasRenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EscalasRenglones_EscalasCabecera_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "EscalasCabecera",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EscalasRenglones_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EscalasDestinos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    DestinoId = table.Column<int>(nullable: true),
                    CabeceraId = table.Column<int>(nullable: true),
                    NivelJerarquicoId = table.Column<int>(nullable: true),
                    ValorExterior = table.Column<double>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EscalasDestinos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EscalasDestinos_EscalasCabecera_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "EscalasCabecera",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EscalasDestinos_Destinos_DestinoId",
                        column: x => x.DestinoId,
                        principalTable: "Destinos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EscalasDestinos_NivelesJerarquicosExterior_NivelJerarquicoId",
                        column: x => x.NivelJerarquicoId,
                        principalTable: "NivelesJerarquicosExterior",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ViaticosCabecera_NivelJerarquicoExteriorId",
                table: "ViaticosCabecera",
                column: "NivelJerarquicoExteriorId");

            migrationBuilder.CreateIndex(
                name: "IX_EscalasDestinos_CabeceraId",
                table: "EscalasDestinos",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_EscalasDestinos_DestinoId",
                table: "EscalasDestinos",
                column: "DestinoId");

            migrationBuilder.CreateIndex(
                name: "IX_EscalasDestinos_NivelJerarquicoId",
                table: "EscalasDestinos",
                column: "NivelJerarquicoId");

            migrationBuilder.CreateIndex(
                name: "IX_EscalasRenglones_CabeceraId",
                table: "EscalasRenglones",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_EscalasRenglones_CategoriaId",
                table: "EscalasRenglones",
                column: "CategoriaId");

            migrationBuilder.AddForeignKey(
                name: "FK_ViaticosCabecera_NivelesJerarquicosExterior_NivelJerarquicoExteriorId",
                table: "ViaticosCabecera",
                column: "NivelJerarquicoExteriorId",
                principalTable: "NivelesJerarquicosExterior",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ViaticosCabecera_NivelesJerarquicosExterior_NivelJerarquicoExteriorId",
                table: "ViaticosCabecera");

            migrationBuilder.DropTable(
                name: "EscalasDestinos");

            migrationBuilder.DropTable(
                name: "EscalasRenglones");

            migrationBuilder.DropTable(
                name: "NivelesJerarquicosExterior");

            migrationBuilder.DropTable(
                name: "EscalasCabecera");

            migrationBuilder.DropIndex(
                name: "IX_ViaticosCabecera_NivelJerarquicoExteriorId",
                table: "ViaticosCabecera");

            migrationBuilder.DropColumn(
                name: "CantidadDias",
                table: "ViaticosRenglones");

            migrationBuilder.DropColumn(
                name: "Comunicacion",
                table: "ViaticosRenglones");

            migrationBuilder.DropColumn(
                name: "IdaPorcentaje",
                table: "ViaticosRenglones");

            migrationBuilder.DropColumn(
                name: "Importe",
                table: "ViaticosRenglones");

            migrationBuilder.DropColumn(
                name: "Pasajes",
                table: "ViaticosRenglones");

            migrationBuilder.DropColumn(
                name: "PermanenciaPorcentaje",
                table: "ViaticosRenglones");

            migrationBuilder.DropColumn(
                name: "Seguros",
                table: "ViaticosRenglones");

            migrationBuilder.DropColumn(
                name: "ValorDia",
                table: "ViaticosRenglones");

            migrationBuilder.DropColumn(
                name: "VueltaPorcentaje",
                table: "ViaticosRenglones");

            migrationBuilder.DropColumn(
                name: "NivelJerarquicoExteriorId",
                table: "ViaticosCabecera");

            migrationBuilder.DropColumn(
                name: "PorcentajeViatico",
                table: "Categorias");
        }
    }
}
