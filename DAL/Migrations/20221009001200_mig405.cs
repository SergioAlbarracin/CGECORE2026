using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig405 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Aprobado",
                table: "PersonasEventos",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "DocumentoRespaldatorioRechazo",
                table: "PersonasEventos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoRechazo",
                table: "PersonasEventos",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Rechazado",
                table: "PersonasEventos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TipoId",
                table: "PersonasEventos",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UsuarioAprobadorId",
                table: "PersonasEventos",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Autorizado",
                table: "Familiares",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "DocumentacionRespaldatoriaRechazo",
                table: "Familiares",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObservacionesRechazo",
                table: "Familiares",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Rechazado",
                table: "Familiares",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UsuarioAutorizadorId",
                table: "Familiares",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PersonasVersiones",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    EventoId = table.Column<int>(nullable: true),
                    TipoDocenteId = table.Column<int>(nullable: true),
                    Apellido = table.Column<string>(nullable: true),
                    Nombres = table.Column<string>(nullable: true),
                    FechaNacimiento = table.Column<DateTime>(nullable: false),
                    Foto = table.Column<byte[]>(nullable: true),
                    Celular = table.Column<string>(nullable: true),
                    Telefono = table.Column<string>(nullable: true),
                    DNI = table.Column<long>(nullable: false),
                    Email = table.Column<string>(nullable: true),
                    CantidadHorasDocente = table.Column<int>(nullable: false),
                    CondicionAFIPId = table.Column<int>(nullable: true),
                    CategoriaId = table.Column<int>(nullable: true),
                    GradoCivilId = table.Column<int>(nullable: true),
                    UnidadId = table.Column<int>(nullable: true),
                    CBU = table.Column<string>(nullable: true),
                    Cuil = table.Column<string>(nullable: true),
                    CuentaBNA = table.Column<string>(nullable: true),
                    NOU = table.Column<int>(nullable: false),
                    SucursalBNAId = table.Column<int>(nullable: true),
                    Escalafon = table.Column<int>(nullable: false),
                    UsuarioActualizadorId = table.Column<long>(nullable: true),
                    FechaHoraActualizacion = table.Column<DateTime>(nullable: false),
                    FechaIngreso = table.Column<DateTime>(nullable: false),
                    AnosExtras = table.Column<int>(nullable: false),
                    MesesExtras = table.Column<int>(nullable: false),
                    Baja = table.Column<DateTime>(nullable: true),
                    Antiguedad = table.Column<int>(nullable: false),
                    TipoDocumentoId = table.Column<int>(nullable: true),
                    SexoId = table.Column<int>(nullable: true),
                    EstadoCivilId = table.Column<int>(nullable: true),
                    ArmaEspecialidadId = table.Column<int>(nullable: true),
                    NumeroObraSocial = table.Column<string>(nullable: true),
                    Calle = table.Column<string>(nullable: true),
                    CantidadPersonasCCD = table.Column<int>(nullable: false),
                    Numero = table.Column<string>(nullable: true),
                    CodigoPostal = table.Column<string>(nullable: true),
                    Localidad = table.Column<string>(nullable: true),
                    ProvinciaId = table.Column<int>(nullable: true),
                    FAX = table.Column<string>(nullable: true),
                    NumerosFichaSeguros = table.Column<string>(nullable: true),
                    NumeroTarjetaDebito = table.Column<string>(nullable: true),
                    PorcentajeZonaEspecifico = table.Column<decimal>(nullable: false),
                    NumeroFichaSeguro = table.Column<int>(nullable: false),
                    PlantaId = table.Column<int>(nullable: true),
                    DependenciaId = table.Column<int>(nullable: true),
                    Quiebra = table.Column<bool>(nullable: false),
                    SituacionEspecial = table.Column<bool>(nullable: false),
                    TipoSituacionEspecialId = table.Column<int>(nullable: true),
                    BajaRetiro = table.Column<DateTime>(nullable: true),
                    BajaReal = table.Column<DateTime>(nullable: true),
                    FechaUltimoAscenso = table.Column<DateTime>(nullable: true),
                    PorcentajeLiquidacion = table.Column<decimal>(nullable: false),
                    TipoBajaId = table.Column<int>(nullable: true),
                    NumeroAfiliado = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonasVersiones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonasVersiones_ArmasEspecialidades_ArmaEspecialidadId",
                        column: x => x.ArmaEspecialidadId,
                        principalTable: "ArmasEspecialidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasVersiones_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasVersiones_CondicionesAFIP_CondicionAFIPId",
                        column: x => x.CondicionAFIPId,
                        principalTable: "CondicionesAFIP",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasVersiones_DependenciasULH_DependenciaId",
                        column: x => x.DependenciaId,
                        principalTable: "DependenciasULH",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasVersiones_TiposEstadosCiviles_EstadoCivilId",
                        column: x => x.EstadoCivilId,
                        principalTable: "TiposEstadosCiviles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasVersiones_PersonasEventos_EventoId",
                        column: x => x.EventoId,
                        principalTable: "PersonasEventos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasVersiones_GradosCiviles_GradoCivilId",
                        column: x => x.GradoCivilId,
                        principalTable: "GradosCiviles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasVersiones_TiposPlantas_PlantaId",
                        column: x => x.PlantaId,
                        principalTable: "TiposPlantas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasVersiones_Provincias_ProvinciaId",
                        column: x => x.ProvinciaId,
                        principalTable: "Provincias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasVersiones_TiposSexo_SexoId",
                        column: x => x.SexoId,
                        principalTable: "TiposSexo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasVersiones_SucursalesBNA_SucursalBNAId",
                        column: x => x.SucursalBNAId,
                        principalTable: "SucursalesBNA",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasVersiones_TiposBajas_TipoBajaId",
                        column: x => x.TipoBajaId,
                        principalTable: "TiposBajas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasVersiones_TiposDocentes_TipoDocenteId",
                        column: x => x.TipoDocenteId,
                        principalTable: "TiposDocentes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasVersiones_TiposDocumento_TipoDocumentoId",
                        column: x => x.TipoDocumentoId,
                        principalTable: "TiposDocumento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasVersiones_TiposSituacionesEspeciales_TipoSituacionEspecialId",
                        column: x => x.TipoSituacionEspecialId,
                        principalTable: "TiposSituacionesEspeciales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasVersiones_Unidades_UnidadId",
                        column: x => x.UnidadId,
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasVersiones_Personas_UsuarioActualizadorId",
                        column: x => x.UsuarioActualizadorId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TiposEventos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposEventos", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEventos_TipoId",
                table: "PersonasEventos",
                column: "TipoId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEventos_UsuarioAprobadorId",
                table: "PersonasEventos",
                column: "UsuarioAprobadorId");

            migrationBuilder.CreateIndex(
                name: "IX_Familiares_UsuarioAutorizadorId",
                table: "Familiares",
                column: "UsuarioAutorizadorId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasVersiones_ArmaEspecialidadId",
                table: "PersonasVersiones",
                column: "ArmaEspecialidadId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasVersiones_CategoriaId",
                table: "PersonasVersiones",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasVersiones_CondicionAFIPId",
                table: "PersonasVersiones",
                column: "CondicionAFIPId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasVersiones_DependenciaId",
                table: "PersonasVersiones",
                column: "DependenciaId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasVersiones_EstadoCivilId",
                table: "PersonasVersiones",
                column: "EstadoCivilId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasVersiones_EventoId",
                table: "PersonasVersiones",
                column: "EventoId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasVersiones_GradoCivilId",
                table: "PersonasVersiones",
                column: "GradoCivilId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasVersiones_PlantaId",
                table: "PersonasVersiones",
                column: "PlantaId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasVersiones_ProvinciaId",
                table: "PersonasVersiones",
                column: "ProvinciaId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasVersiones_SexoId",
                table: "PersonasVersiones",
                column: "SexoId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasVersiones_SucursalBNAId",
                table: "PersonasVersiones",
                column: "SucursalBNAId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasVersiones_TipoBajaId",
                table: "PersonasVersiones",
                column: "TipoBajaId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasVersiones_TipoDocenteId",
                table: "PersonasVersiones",
                column: "TipoDocenteId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasVersiones_TipoDocumentoId",
                table: "PersonasVersiones",
                column: "TipoDocumentoId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasVersiones_TipoSituacionEspecialId",
                table: "PersonasVersiones",
                column: "TipoSituacionEspecialId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasVersiones_UnidadId",
                table: "PersonasVersiones",
                column: "UnidadId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasVersiones_UsuarioActualizadorId",
                table: "PersonasVersiones",
                column: "UsuarioActualizadorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Familiares_Personas_UsuarioAutorizadorId",
                table: "Familiares",
                column: "UsuarioAutorizadorId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasEventos_TiposEventos_TipoId",
                table: "PersonasEventos",
                column: "TipoId",
                principalTable: "TiposEventos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasEventos_Personas_UsuarioAprobadorId",
                table: "PersonasEventos",
                column: "UsuarioAprobadorId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Familiares_Personas_UsuarioAutorizadorId",
                table: "Familiares");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonasEventos_TiposEventos_TipoId",
                table: "PersonasEventos");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonasEventos_Personas_UsuarioAprobadorId",
                table: "PersonasEventos");

            migrationBuilder.DropTable(
                name: "PersonasVersiones");

            migrationBuilder.DropTable(
                name: "TiposEventos");

            migrationBuilder.DropIndex(
                name: "IX_PersonasEventos_TipoId",
                table: "PersonasEventos");

            migrationBuilder.DropIndex(
                name: "IX_PersonasEventos_UsuarioAprobadorId",
                table: "PersonasEventos");

            migrationBuilder.DropIndex(
                name: "IX_Familiares_UsuarioAutorizadorId",
                table: "Familiares");

            migrationBuilder.DropColumn(
                name: "Aprobado",
                table: "PersonasEventos");

            migrationBuilder.DropColumn(
                name: "DocumentoRespaldatorioRechazo",
                table: "PersonasEventos");

            migrationBuilder.DropColumn(
                name: "MotivoRechazo",
                table: "PersonasEventos");

            migrationBuilder.DropColumn(
                name: "Rechazado",
                table: "PersonasEventos");

            migrationBuilder.DropColumn(
                name: "TipoId",
                table: "PersonasEventos");

            migrationBuilder.DropColumn(
                name: "UsuarioAprobadorId",
                table: "PersonasEventos");

            migrationBuilder.DropColumn(
                name: "Autorizado",
                table: "Familiares");

            migrationBuilder.DropColumn(
                name: "DocumentacionRespaldatoriaRechazo",
                table: "Familiares");

            migrationBuilder.DropColumn(
                name: "ObservacionesRechazo",
                table: "Familiares");

            migrationBuilder.DropColumn(
                name: "Rechazado",
                table: "Familiares");

            migrationBuilder.DropColumn(
                name: "UsuarioAutorizadorId",
                table: "Familiares");
        }
    }
}
