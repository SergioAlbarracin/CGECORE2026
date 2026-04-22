using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig360 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "UbicacionesGeograficas",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UsuarioBajaId",
                table: "UbicacionesGeograficas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "Proyectos",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "Programas",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Numero",
                table: "Programas",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "Monedas",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UsuarioBajaId",
                table: "Monedas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Codigo",
                table: "FuentesFinanciamiento",
                nullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "PorcentajeFijo",
                table: "ConceptosHaberes",
                nullable: false,
                oldClrType: typeof(decimal));

            migrationBuilder.CreateTable(
                name: "EstructurasProgramaticas",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    FuenteFinanciamientoId = table.Column<int>(nullable: true),
                    EjercicioId = table.Column<int>(nullable: true),
                    ActividadesId = table.Column<int>(nullable: true),
                    ActividaInternaId = table.Column<int>(nullable: true),
                    ObraId = table.Column<int>(nullable: true),
                    MonedaId = table.Column<int>(nullable: true),
                    SubProgramaId = table.Column<int>(nullable: true),
                    UbicacionGeograficaId = table.Column<int>(nullable: true),
                    FechaBaja = table.Column<DateTime>(nullable: true),
                    UsuarioBajaId = table.Column<long>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstructurasProgramaticas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EstructurasProgramaticas_ActividadesInternas_ActividaInternaId",
                        column: x => x.ActividaInternaId,
                        principalTable: "ActividadesInternas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EstructurasProgramaticas_Actividades_ActividadesId",
                        column: x => x.ActividadesId,
                        principalTable: "Actividades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EstructurasProgramaticas_Ejercicios_EjercicioId",
                        column: x => x.EjercicioId,
                        principalTable: "Ejercicios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EstructurasProgramaticas_FuentesFinanciamiento_FuenteFinanciamientoId",
                        column: x => x.FuenteFinanciamientoId,
                        principalTable: "FuentesFinanciamiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EstructurasProgramaticas_Monedas_MonedaId",
                        column: x => x.MonedaId,
                        principalTable: "Monedas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EstructurasProgramaticas_Obras_ObraId",
                        column: x => x.ObraId,
                        principalTable: "Obras",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EstructurasProgramaticas_SubProgramas_SubProgramaId",
                        column: x => x.SubProgramaId,
                        principalTable: "SubProgramas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EstructurasProgramaticas_UbicacionesGeograficas_UbicacionGeograficaId",
                        column: x => x.UbicacionGeograficaId,
                        principalTable: "UbicacionesGeograficas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EstructurasProgramaticas_Personas_UsuarioBajaId",
                        column: x => x.UsuarioBajaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UbicacionesGeograficas_UsuarioBajaId",
                table: "UbicacionesGeograficas",
                column: "UsuarioBajaId");

            migrationBuilder.CreateIndex(
                name: "IX_Monedas_UsuarioBajaId",
                table: "Monedas",
                column: "UsuarioBajaId");

            migrationBuilder.CreateIndex(
                name: "IX_EstructurasProgramaticas_ActividaInternaId",
                table: "EstructurasProgramaticas",
                column: "ActividaInternaId");

            migrationBuilder.CreateIndex(
                name: "IX_EstructurasProgramaticas_ActividadesId",
                table: "EstructurasProgramaticas",
                column: "ActividadesId");

            migrationBuilder.CreateIndex(
                name: "IX_EstructurasProgramaticas_EjercicioId",
                table: "EstructurasProgramaticas",
                column: "EjercicioId");

            migrationBuilder.CreateIndex(
                name: "IX_EstructurasProgramaticas_FuenteFinanciamientoId",
                table: "EstructurasProgramaticas",
                column: "FuenteFinanciamientoId");

            migrationBuilder.CreateIndex(
                name: "IX_EstructurasProgramaticas_MonedaId",
                table: "EstructurasProgramaticas",
                column: "MonedaId");

            migrationBuilder.CreateIndex(
                name: "IX_EstructurasProgramaticas_ObraId",
                table: "EstructurasProgramaticas",
                column: "ObraId");

            migrationBuilder.CreateIndex(
                name: "IX_EstructurasProgramaticas_SubProgramaId",
                table: "EstructurasProgramaticas",
                column: "SubProgramaId");

            migrationBuilder.CreateIndex(
                name: "IX_EstructurasProgramaticas_UbicacionGeograficaId",
                table: "EstructurasProgramaticas",
                column: "UbicacionGeograficaId");

            migrationBuilder.CreateIndex(
                name: "IX_EstructurasProgramaticas_UsuarioBajaId",
                table: "EstructurasProgramaticas",
                column: "UsuarioBajaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Monedas_Personas_UsuarioBajaId",
                table: "Monedas",
                column: "UsuarioBajaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UbicacionesGeograficas_Personas_UsuarioBajaId",
                table: "UbicacionesGeograficas",
                column: "UsuarioBajaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Monedas_Personas_UsuarioBajaId",
                table: "Monedas");

            migrationBuilder.DropForeignKey(
                name: "FK_UbicacionesGeograficas_Personas_UsuarioBajaId",
                table: "UbicacionesGeograficas");

            migrationBuilder.DropTable(
                name: "EstructurasProgramaticas");

            migrationBuilder.DropIndex(
                name: "IX_UbicacionesGeograficas_UsuarioBajaId",
                table: "UbicacionesGeograficas");

            migrationBuilder.DropIndex(
                name: "IX_Monedas_UsuarioBajaId",
                table: "Monedas");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "UbicacionesGeograficas");

            migrationBuilder.DropColumn(
                name: "UsuarioBajaId",
                table: "UbicacionesGeograficas");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "Proyectos");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "Programas");

            migrationBuilder.DropColumn(
                name: "Numero",
                table: "Programas");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "Monedas");

            migrationBuilder.DropColumn(
                name: "UsuarioBajaId",
                table: "Monedas");

            migrationBuilder.DropColumn(
                name: "Codigo",
                table: "FuentesFinanciamiento");

            migrationBuilder.AlterColumn<decimal>(
                name: "PorcentajeFijo",
                table: "ConceptosHaberes",
                nullable: false,
                oldClrType: typeof(float));
        }
    }
}
