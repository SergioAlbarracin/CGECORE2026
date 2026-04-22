using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig589 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CertificadEfectivizacionTrasladoPersonas_LiquidacionesPersonas_PersonaId",
                table: "CertificadEfectivizacionTrasladoPersonas");

            migrationBuilder.DropForeignKey(
                name: "FK_CertificadEfectivizacionTrasladoPersonas_Usuarios_UsuarioId",
                table: "CertificadEfectivizacionTrasladoPersonas");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_CertificadEfectivizacionTrasladoPersonas_PersonaId",
                table: "CertificadEfectivizacionTrasladoPersonas");

            migrationBuilder.DropColumn(
                name: "Documento",
                table: "CertificadEfectivizacionTrasladoPersonas");

            migrationBuilder.DropColumn(
                name: "FechaHora",
                table: "CertificadEfectivizacionTrasladoPersonas");

            migrationBuilder.DropColumn(
                name: "FirmadoJUnidad",
                table: "CertificadEfectivizacionTrasladoPersonas");

            migrationBuilder.DropColumn(
                name: "FirmadoOfPers",
                table: "CertificadEfectivizacionTrasladoPersonas");

            migrationBuilder.DropColumn(
                name: "FirmadoPersona",
                table: "CertificadEfectivizacionTrasladoPersonas");

            migrationBuilder.DropColumn(
                name: "PersonaId",
                table: "CertificadEfectivizacionTrasladoPersonas");

            migrationBuilder.RenameColumn(
                name: "UsuarioId",
                table: "CertificadEfectivizacionTrasladoPersonas",
                newName: "TipoParienteId");

            migrationBuilder.RenameColumn(
                name: "Token",
                table: "CertificadEfectivizacionTrasladoPersonas",
                newName: "Nombres");

            migrationBuilder.RenameIndex(
                name: "IX_CertificadEfectivizacionTrasladoPersonas_UsuarioId",
                table: "CertificadEfectivizacionTrasladoPersonas",
                newName: "IX_CertificadEfectivizacionTrasladoPersonas_TipoParienteId");

            migrationBuilder.AddColumn<byte[]>(
                name: "DocumentacionRespaldatoria",
                table: "CertificadoEfectivizacionTraslado",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Apellido",
                table: "CertificadEfectivizacionTrasladoPersonas",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CabeceraId",
                table: "CertificadEfectivizacionTrasladoPersonas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DNI",
                table: "CertificadEfectivizacionTrasladoPersonas",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FamiliarId",
                table: "CertificadEfectivizacionTrasladoPersonas",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CertificadEfectivizacionTrasladoPersonas_CabeceraId",
                table: "CertificadEfectivizacionTrasladoPersonas",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_CertificadEfectivizacionTrasladoPersonas_FamiliarId",
                table: "CertificadEfectivizacionTrasladoPersonas",
                column: "FamiliarId");

            migrationBuilder.AddForeignKey(
                name: "FK_CertificadEfectivizacionTrasladoPersonas_CertificadoEfectivizacionTraslado_CabeceraId",
                table: "CertificadEfectivizacionTrasladoPersonas",
                column: "CabeceraId",
                principalTable: "CertificadoEfectivizacionTraslado",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CertificadEfectivizacionTrasladoPersonas_Familiares_FamiliarId",
                table: "CertificadEfectivizacionTrasladoPersonas",
                column: "FamiliarId",
                principalTable: "Familiares",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CertificadEfectivizacionTrasladoPersonas_Parentescos_TipoParienteId",
                table: "CertificadEfectivizacionTrasladoPersonas",
                column: "TipoParienteId",
                principalTable: "Parentescos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CertificadEfectivizacionTrasladoPersonas_CertificadoEfectivizacionTraslado_CabeceraId",
                table: "CertificadEfectivizacionTrasladoPersonas");

            migrationBuilder.DropForeignKey(
                name: "FK_CertificadEfectivizacionTrasladoPersonas_Familiares_FamiliarId",
                table: "CertificadEfectivizacionTrasladoPersonas");

            migrationBuilder.DropForeignKey(
                name: "FK_CertificadEfectivizacionTrasladoPersonas_Parentescos_TipoParienteId",
                table: "CertificadEfectivizacionTrasladoPersonas");

            migrationBuilder.DropIndex(
                name: "IX_CertificadEfectivizacionTrasladoPersonas_CabeceraId",
                table: "CertificadEfectivizacionTrasladoPersonas");

            migrationBuilder.DropIndex(
                name: "IX_CertificadEfectivizacionTrasladoPersonas_FamiliarId",
                table: "CertificadEfectivizacionTrasladoPersonas");

            migrationBuilder.DropColumn(
                name: "DocumentacionRespaldatoria",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropColumn(
                name: "Apellido",
                table: "CertificadEfectivizacionTrasladoPersonas");

            migrationBuilder.DropColumn(
                name: "CabeceraId",
                table: "CertificadEfectivizacionTrasladoPersonas");

            migrationBuilder.DropColumn(
                name: "DNI",
                table: "CertificadEfectivizacionTrasladoPersonas");

            migrationBuilder.DropColumn(
                name: "FamiliarId",
                table: "CertificadEfectivizacionTrasladoPersonas");

            migrationBuilder.RenameColumn(
                name: "TipoParienteId",
                table: "CertificadEfectivizacionTrasladoPersonas",
                newName: "UsuarioId");

            migrationBuilder.RenameColumn(
                name: "Nombres",
                table: "CertificadEfectivizacionTrasladoPersonas",
                newName: "Token");

            migrationBuilder.RenameIndex(
                name: "IX_CertificadEfectivizacionTrasladoPersonas_TipoParienteId",
                table: "CertificadEfectivizacionTrasladoPersonas",
                newName: "IX_CertificadEfectivizacionTrasladoPersonas_UsuarioId");

            migrationBuilder.AddColumn<byte[]>(
                name: "Documento",
                table: "CertificadEfectivizacionTrasladoPersonas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaHora",
                table: "CertificadEfectivizacionTrasladoPersonas",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FirmadoJUnidad",
                table: "CertificadEfectivizacionTrasladoPersonas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FirmadoOfPers",
                table: "CertificadEfectivizacionTrasladoPersonas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FirmadoPersona",
                table: "CertificadEfectivizacionTrasladoPersonas",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "PersonaId",
                table: "CertificadEfectivizacionTrasladoPersonas",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    DNI = table.Column<int>(nullable: false),
                    EnMicPersonas20 = table.Column<bool>(nullable: false),
                    Escalafon = table.Column<int>(nullable: false),
                    FullName = table.Column<string>(nullable: true),
                    Mail = table.Column<string>(nullable: true),
                    Password = table.Column<string>(nullable: true),
                    Perfil = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CertificadEfectivizacionTrasladoPersonas_PersonaId",
                table: "CertificadEfectivizacionTrasladoPersonas",
                column: "PersonaId");

            migrationBuilder.AddForeignKey(
                name: "FK_CertificadEfectivizacionTrasladoPersonas_LiquidacionesPersonas_PersonaId",
                table: "CertificadEfectivizacionTrasladoPersonas",
                column: "PersonaId",
                principalTable: "LiquidacionesPersonas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CertificadEfectivizacionTrasladoPersonas_Usuarios_UsuarioId",
                table: "CertificadEfectivizacionTrasladoPersonas",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
