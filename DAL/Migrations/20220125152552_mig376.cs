using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig376 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EstadosSolicitudesPresupuestarias",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosSolicitudesPresupuestarias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposSolicitudesPresupuestarias",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposSolicitudesPresupuestarias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SolicitudesPresupuestarias",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    SAFId = table.Column<int>(nullable: true),
                    FechaHora = table.Column<DateTime>(nullable: false),
                    Descripcion = table.Column<string>(nullable: true),
                    UsuarioSAFId = table.Column<long>(nullable: true),
                    TipoId = table.Column<int>(nullable: true),
                    Token = table.Column<string>(nullable: true),
                    QR = table.Column<byte[]>(nullable: true),
                    AprobadoPorId = table.Column<long>(nullable: true),
                    ApobadoFecha = table.Column<DateTime>(nullable: true),
                    EstadoId = table.Column<int>(nullable: true),
                    MotivoRechazo = table.Column<string>(nullable: true),
                    EjercicioId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SolicitudesPresupuestarias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SolicitudesPresupuestarias_Personas_AprobadoPorId",
                        column: x => x.AprobadoPorId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SolicitudesPresupuestarias_Ejercicios_EjercicioId",
                        column: x => x.EjercicioId,
                        principalTable: "Ejercicios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SolicitudesPresupuestarias_EstadosSolicitudesPresupuestarias_EstadoId",
                        column: x => x.EstadoId,
                        principalTable: "EstadosSolicitudesPresupuestarias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SolicitudesPresupuestarias_SAF_SAFId",
                        column: x => x.SAFId,
                        principalTable: "SAF",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SolicitudesPresupuestarias_TiposSolicitudesPresupuestarias_TipoId",
                        column: x => x.TipoId,
                        principalTable: "TiposSolicitudesPresupuestarias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SolicitudesPresupuestarias_Personas_UsuarioSAFId",
                        column: x => x.UsuarioSAFId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SolicitudesPresupuestariasRenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CabeceraId = table.Column<int>(nullable: true),
                    EstructuraId = table.Column<int>(nullable: true),
                    Compromiso = table.Column<decimal>(nullable: false),
                    Devengado = table.Column<decimal>(nullable: false),
                    Descripcion = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SolicitudesPresupuestariasRenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SolicitudesPresupuestariasRenglones_SolicitudesPresupuestarias_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "SolicitudesPresupuestarias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SolicitudesPresupuestariasRenglones_EstructurasProgramaticas_EstructuraId",
                        column: x => x.EstructuraId,
                        principalTable: "EstructurasProgramaticas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesPresupuestarias_AprobadoPorId",
                table: "SolicitudesPresupuestarias",
                column: "AprobadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesPresupuestarias_EjercicioId",
                table: "SolicitudesPresupuestarias",
                column: "EjercicioId");

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesPresupuestarias_EstadoId",
                table: "SolicitudesPresupuestarias",
                column: "EstadoId");

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesPresupuestarias_SAFId",
                table: "SolicitudesPresupuestarias",
                column: "SAFId");

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesPresupuestarias_TipoId",
                table: "SolicitudesPresupuestarias",
                column: "TipoId");

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesPresupuestarias_UsuarioSAFId",
                table: "SolicitudesPresupuestarias",
                column: "UsuarioSAFId");

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesPresupuestariasRenglones_CabeceraId",
                table: "SolicitudesPresupuestariasRenglones",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesPresupuestariasRenglones_EstructuraId",
                table: "SolicitudesPresupuestariasRenglones",
                column: "EstructuraId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SolicitudesPresupuestariasRenglones");

            migrationBuilder.DropTable(
                name: "SolicitudesPresupuestarias");

            migrationBuilder.DropTable(
                name: "EstadosSolicitudesPresupuestarias");

            migrationBuilder.DropTable(
                name: "TiposSolicitudesPresupuestarias");
        }
    }
}
