using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig430 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AvisadoULH",
                table: "PersonasEventos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CUIT",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CondicionIVAId",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Alumnos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Apellido = table.Column<string>(nullable: true),
                    Nombres = table.Column<string>(nullable: true),
                    DNI = table.Column<int>(nullable: false),
                    eMail = table.Column<string>(nullable: true),
                    Telefono = table.Column<string>(nullable: true),
                    Domicilio = table.Column<string>(nullable: true),
                    Localidad = table.Column<string>(nullable: true),
                    CodigoPostal = table.Column<string>(nullable: true),
                    ProvinciaId = table.Column<int>(nullable: true),
                    UsuarioBajaId = table.Column<long>(nullable: true),
                    FechaBaja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alumnos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Alumnos_Provincias_ProvinciaId",
                        column: x => x.ProvinciaId,
                        principalTable: "Provincias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Alumnos_Personas_UsuarioBajaId",
                        column: x => x.UsuarioBajaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConceptosMAE",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    Codigo = table.Column<string>(nullable: true),
                    UnidadId = table.Column<int>(nullable: true),
                    UsuarioBajaId = table.Column<long>(nullable: true),
                    FechaBaja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConceptosMAE", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConceptosMAE_Unidades_UnidadId",
                        column: x => x.UnidadId,
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConceptosMAE_Personas_UsuarioBajaId",
                        column: x => x.UsuarioBajaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "condicionesIVA",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_condicionesIVA", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Niveles",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    UsuarioBajaId = table.Column<long>(nullable: true),
                    FechaBaja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Niveles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Niveles_Personas_UsuarioBajaId",
                        column: x => x.UsuarioBajaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AlumnosResponsable",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AlumnoId = table.Column<int>(nullable: true),
                    ResponsableId = table.Column<long>(nullable: true),
                    Desde = table.Column<DateTime>(nullable: true),
                    Hasta = table.Column<DateTime>(nullable: true),
                    UsuarioBajaId = table.Column<long>(nullable: true),
                    FechaBaja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlumnosResponsable", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AlumnosResponsable_Alumnos_AlumnoId",
                        column: x => x.AlumnoId,
                        principalTable: "Alumnos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AlumnosResponsable_Personas_ResponsableId",
                        column: x => x.ResponsableId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AlumnosResponsable_Personas_UsuarioBajaId",
                        column: x => x.UsuarioBajaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Facturas",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    UsuarioBajaId = table.Column<long>(nullable: true),
                    FechaBaja = table.Column<DateTime>(nullable: true),
                    AlumnoId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Facturas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Facturas_Alumnos_AlumnoId",
                        column: x => x.AlumnoId,
                        principalTable: "Alumnos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Facturas_Personas_UsuarioBajaId",
                        column: x => x.UsuarioBajaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CuotasMAE",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ConceptoId = table.Column<int>(nullable: true),
                    Desde = table.Column<DateTime>(nullable: true),
                    Hasta = table.Column<DateTime>(nullable: true),
                    Importe = table.Column<decimal>(nullable: false),
                    UsuarioBajaId = table.Column<long>(nullable: true),
                    FechaBaja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CuotasMAE", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CuotasMAE_ConceptosMAE_ConceptoId",
                        column: x => x.ConceptoId,
                        principalTable: "ConceptosMAE",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CuotasMAE_Personas_UsuarioBajaId",
                        column: x => x.UsuarioBajaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cursos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    Codigo = table.Column<string>(nullable: true),
                    UnidadId = table.Column<int>(nullable: true),
                    NivelId = table.Column<int>(nullable: true),
                    UsuarioBajaId = table.Column<long>(nullable: true),
                    FechaBaja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cursos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cursos_Niveles_NivelId",
                        column: x => x.NivelId,
                        principalTable: "Niveles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cursos_Unidades_UnidadId",
                        column: x => x.UnidadId,
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cursos_Personas_UsuarioBajaId",
                        column: x => x.UsuarioBajaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AlumnosCursos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AlumnoId = table.Column<int>(nullable: true),
                    CursoId = table.Column<int>(nullable: true),
                    Inicio = table.Column<DateTime>(nullable: true),
                    Final = table.Column<DateTime>(nullable: true),
                    UsuarioBajaId = table.Column<long>(nullable: true),
                    FechaBaja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlumnosCursos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AlumnosCursos_Alumnos_AlumnoId",
                        column: x => x.AlumnoId,
                        principalTable: "Alumnos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AlumnosCursos_Cursos_CursoId",
                        column: x => x.CursoId,
                        principalTable: "Cursos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AlumnosCursos_Personas_UsuarioBajaId",
                        column: x => x.UsuarioBajaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Personas_CondicionIVAId",
                table: "Personas",
                column: "CondicionIVAId");

            migrationBuilder.CreateIndex(
                name: "IX_Alumnos_ProvinciaId",
                table: "Alumnos",
                column: "ProvinciaId");

            migrationBuilder.CreateIndex(
                name: "IX_Alumnos_UsuarioBajaId",
                table: "Alumnos",
                column: "UsuarioBajaId");

            migrationBuilder.CreateIndex(
                name: "IX_AlumnosCursos_AlumnoId",
                table: "AlumnosCursos",
                column: "AlumnoId");

            migrationBuilder.CreateIndex(
                name: "IX_AlumnosCursos_CursoId",
                table: "AlumnosCursos",
                column: "CursoId");

            migrationBuilder.CreateIndex(
                name: "IX_AlumnosCursos_UsuarioBajaId",
                table: "AlumnosCursos",
                column: "UsuarioBajaId");

            migrationBuilder.CreateIndex(
                name: "IX_AlumnosResponsable_AlumnoId",
                table: "AlumnosResponsable",
                column: "AlumnoId");

            migrationBuilder.CreateIndex(
                name: "IX_AlumnosResponsable_ResponsableId",
                table: "AlumnosResponsable",
                column: "ResponsableId");

            migrationBuilder.CreateIndex(
                name: "IX_AlumnosResponsable_UsuarioBajaId",
                table: "AlumnosResponsable",
                column: "UsuarioBajaId");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosMAE_UnidadId",
                table: "ConceptosMAE",
                column: "UnidadId");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosMAE_UsuarioBajaId",
                table: "ConceptosMAE",
                column: "UsuarioBajaId");

            migrationBuilder.CreateIndex(
                name: "IX_CuotasMAE_ConceptoId",
                table: "CuotasMAE",
                column: "ConceptoId");

            migrationBuilder.CreateIndex(
                name: "IX_CuotasMAE_UsuarioBajaId",
                table: "CuotasMAE",
                column: "UsuarioBajaId");

            migrationBuilder.CreateIndex(
                name: "IX_Cursos_NivelId",
                table: "Cursos",
                column: "NivelId");

            migrationBuilder.CreateIndex(
                name: "IX_Cursos_UnidadId",
                table: "Cursos",
                column: "UnidadId");

            migrationBuilder.CreateIndex(
                name: "IX_Cursos_UsuarioBajaId",
                table: "Cursos",
                column: "UsuarioBajaId");

            migrationBuilder.CreateIndex(
                name: "IX_Facturas_AlumnoId",
                table: "Facturas",
                column: "AlumnoId");

            migrationBuilder.CreateIndex(
                name: "IX_Facturas_UsuarioBajaId",
                table: "Facturas",
                column: "UsuarioBajaId");

            migrationBuilder.CreateIndex(
                name: "IX_Niveles_UsuarioBajaId",
                table: "Niveles",
                column: "UsuarioBajaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_condicionesIVA_CondicionIVAId",
                table: "Personas",
                column: "CondicionIVAId",
                principalTable: "condicionesIVA",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_condicionesIVA_CondicionIVAId",
                table: "Personas");

            migrationBuilder.DropTable(
                name: "AlumnosCursos");

            migrationBuilder.DropTable(
                name: "AlumnosResponsable");

            migrationBuilder.DropTable(
                name: "condicionesIVA");

            migrationBuilder.DropTable(
                name: "CuotasMAE");

            migrationBuilder.DropTable(
                name: "Facturas");

            migrationBuilder.DropTable(
                name: "Cursos");

            migrationBuilder.DropTable(
                name: "ConceptosMAE");

            migrationBuilder.DropTable(
                name: "Alumnos");

            migrationBuilder.DropTable(
                name: "Niveles");

            migrationBuilder.DropIndex(
                name: "IX_Personas_CondicionIVAId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "AvisadoULH",
                table: "PersonasEventos");

            migrationBuilder.DropColumn(
                name: "CUIT",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "CondicionIVAId",
                table: "Personas");
        }
    }
}
