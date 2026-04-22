using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig11 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OtroEmpleadorCUIT",
                table: "CertificacionesGanancias",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtroEmpleadorRazonSocial",
                table: "CertificacionesGanancias",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OtroEmpleadorCUIT",
                table: "CertificacionesGanancias");

            migrationBuilder.DropColumn(
                name: "OtroEmpleadorRazonSocial",
                table: "CertificacionesGanancias");
        }
    }
}
