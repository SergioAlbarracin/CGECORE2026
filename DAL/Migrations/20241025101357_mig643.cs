using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig643 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "UsuarioCargaId",
                table: "CertificadoEfectivizacionTraslado",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CertificadoEfectivizacionTraslado_UsuarioCargaId",
                table: "CertificadoEfectivizacionTraslado",
                column: "UsuarioCargaId");

            migrationBuilder.AddForeignKey(
                name: "FK_CertificadoEfectivizacionTraslado_Personas_UsuarioCargaId",
                table: "CertificadoEfectivizacionTraslado",
                column: "UsuarioCargaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CertificadoEfectivizacionTraslado_Personas_UsuarioCargaId",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropIndex(
                name: "IX_CertificadoEfectivizacionTraslado_UsuarioCargaId",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropColumn(
                name: "UsuarioCargaId",
                table: "CertificadoEfectivizacionTraslado");
        }
    }
}
