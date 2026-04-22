using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig671 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ImporteCargo",
                table: "CertificadoEfectivizacionTraslado",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "MotivoCargo",
                table: "CertificadoEfectivizacionTraslado",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeDescuento",
                table: "CertificadoEfectivizacionTraslado",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SaldoCargo",
                table: "CertificadoEfectivizacionTraslado",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImporteCargo",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropColumn(
                name: "MotivoCargo",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropColumn(
                name: "PorcentajeDescuento",
                table: "CertificadoEfectivizacionTraslado");

            migrationBuilder.DropColumn(
                name: "SaldoCargo",
                table: "CertificadoEfectivizacionTraslado");
        }
    }
}
