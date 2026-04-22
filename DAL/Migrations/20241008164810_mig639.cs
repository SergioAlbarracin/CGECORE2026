using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig639 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "UsuarioRechazaId",
                table: "CertificadoEfectivizacionTraslado",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CertificadoEfectivizacionTraslado_UsuarioRechazaId",
                table: "CertificadoEfectivizacionTraslado",
                column: "UsuarioRechazaId");

            migrationBuilder.AddForeignKey(
                name: "FK_CertificadoEfectivizacionTraslado_Personas_UsuarioRechazaId",
                table: "CertificadoEfectivizacionTraslado",
                column: "UsuarioRechazaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CertificadoEfectivizacionTraslado_Personas_UsuarioRechazaId",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropIndex(
                name: "IX_CertificadoEfectivizacionTraslado_UsuarioRechazaId",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropColumn(
                name: "UsuarioRechazaId",
                table: "CertificadoEfectivizacionTraslado");
        }
    }
}
