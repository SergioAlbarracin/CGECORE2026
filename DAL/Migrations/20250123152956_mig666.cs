using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig666 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "liquidacionesJuiciosCabecera",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Fecha = table.Column<DateTime>(nullable: false),
                    Autos = table.Column<string>(nullable: true),
                    Juzgado = table.Column<string>(nullable: true),
                    Observaciones = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_liquidacionesJuiciosCabecera", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "liquidacionesJuiciosRenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CabeceraId = table.Column<int>(nullable: true),
                    PersonaId = table.Column<long>(nullable: true),
                    Desde = table.Column<DateTime>(nullable: false),
                    Hasta = table.Column<DateTime>(nullable: false),
                    TasaActiva = table.Column<decimal>(nullable: false),
                    TasaPasiva = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_liquidacionesJuiciosRenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_liquidacionesJuiciosRenglones_liquidacionesJuiciosCabecera_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "liquidacionesJuiciosCabecera",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_liquidacionesJuiciosRenglones_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "liquidacionesJuiciosPeriodos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    RenglonId = table.Column<int>(nullable: true),
                    CabeceraId = table.Column<int>(nullable: true),
                    PeriodoId = table.Column<int>(nullable: true),
                    ValorOriginal = table.Column<decimal>(nullable: false),
                    ValorNuevo = table.Column<decimal>(nullable: false),
                    Diferencia = table.Column<decimal>(nullable: false),
                    Interes = table.Column<decimal>(nullable: false),
                    Importe = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_liquidacionesJuiciosPeriodos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_liquidacionesJuiciosPeriodos_liquidacionesJuiciosCabecera_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "liquidacionesJuiciosCabecera",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_liquidacionesJuiciosPeriodos_LiquidacionesMensuales_PeriodoId",
                        column: x => x.PeriodoId,
                        principalTable: "LiquidacionesMensuales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_liquidacionesJuiciosPeriodos_liquidacionesJuiciosRenglones_RenglonId",
                        column: x => x.RenglonId,
                        principalTable: "liquidacionesJuiciosRenglones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_liquidacionesJuiciosPeriodos_CabeceraId",
                table: "liquidacionesJuiciosPeriodos",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_liquidacionesJuiciosPeriodos_PeriodoId",
                table: "liquidacionesJuiciosPeriodos",
                column: "PeriodoId");

            migrationBuilder.CreateIndex(
                name: "IX_liquidacionesJuiciosPeriodos_RenglonId",
                table: "liquidacionesJuiciosPeriodos",
                column: "RenglonId");

            migrationBuilder.CreateIndex(
                name: "IX_liquidacionesJuiciosRenglones_CabeceraId",
                table: "liquidacionesJuiciosRenglones",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_liquidacionesJuiciosRenglones_PersonaId",
                table: "liquidacionesJuiciosRenglones",
                column: "PersonaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "liquidacionesJuiciosPeriodos");

            migrationBuilder.DropTable(
                name: "liquidacionesJuiciosRenglones");

            migrationBuilder.DropTable(
                name: "liquidacionesJuiciosCabecera");
        }
    }
}
