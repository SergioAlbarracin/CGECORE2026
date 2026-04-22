using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig681 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmpleadorAgenteRetencionId",
                table: "CertificacionesGanancias",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LiquidacionPersonaId",
                table: "CertificacionesGanancias",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CertificacionesGanancias_EmpleadorAgenteRetencionId",
                table: "CertificacionesGanancias",
                column: "EmpleadorAgenteRetencionId");

            migrationBuilder.CreateIndex(
                name: "IX_CertificacionesGanancias_LiquidacionPersonaId",
                table: "CertificacionesGanancias",
                column: "LiquidacionPersonaId");

            migrationBuilder.AddForeignKey(
                name: "FK_CertificacionesGanancias_PresentacionesGananciasEmpleadores_EmpleadorAgenteRetencionId",
                table: "CertificacionesGanancias",
                column: "EmpleadorAgenteRetencionId",
                principalTable: "PresentacionesGananciasEmpleadores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CertificacionesGanancias_LiquidacionesPersonas_LiquidacionPersonaId",
                table: "CertificacionesGanancias",
                column: "LiquidacionPersonaId",
                principalTable: "LiquidacionesPersonas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CertificacionesGanancias_PresentacionesGananciasEmpleadores_EmpleadorAgenteRetencionId",
                table: "CertificacionesGanancias");

            migrationBuilder.DropForeignKey(
                name: "FK_CertificacionesGanancias_LiquidacionesPersonas_LiquidacionPersonaId",
                table: "CertificacionesGanancias");

            migrationBuilder.DropIndex(
                name: "IX_CertificacionesGanancias_EmpleadorAgenteRetencionId",
                table: "CertificacionesGanancias");

            migrationBuilder.DropIndex(
                name: "IX_CertificacionesGanancias_LiquidacionPersonaId",
                table: "CertificacionesGanancias");

            migrationBuilder.DropColumn(
                name: "EmpleadorAgenteRetencionId",
                table: "CertificacionesGanancias");

            migrationBuilder.DropColumn(
                name: "LiquidacionPersonaId",
                table: "CertificacionesGanancias");
        }
    }
}
