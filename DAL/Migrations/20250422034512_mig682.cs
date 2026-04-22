using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig682 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UltimaPresentacionId",
                table: "CertificacionesGanancias",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CertificacionesGanancias_UltimaPresentacionId",
                table: "CertificacionesGanancias",
                column: "UltimaPresentacionId");

            migrationBuilder.AddForeignKey(
                name: "FK_CertificacionesGanancias_PresentacionesGanancias_UltimaPresentacionId",
                table: "CertificacionesGanancias",
                column: "UltimaPresentacionId",
                principalTable: "PresentacionesGanancias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CertificacionesGanancias_PresentacionesGanancias_UltimaPresentacionId",
                table: "CertificacionesGanancias");

            migrationBuilder.DropIndex(
                name: "IX_CertificacionesGanancias_UltimaPresentacionId",
                table: "CertificacionesGanancias");

            migrationBuilder.DropColumn(
                name: "UltimaPresentacionId",
                table: "CertificacionesGanancias");
        }
    }
}
