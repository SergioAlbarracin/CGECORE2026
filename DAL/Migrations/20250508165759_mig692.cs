using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig692 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AlquileresInmuebles10Porciento",
                table: "CertificacionesGanancias",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ImpuestoRetenidoCedular",
                table: "CertificacionesGanancias",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AlquileresInmuebles10Porciento",
                table: "CertificacionesGanancias");

            migrationBuilder.DropColumn(
                name: "ImpuestoRetenidoCedular",
                table: "CertificacionesGanancias");
        }
    }
}
