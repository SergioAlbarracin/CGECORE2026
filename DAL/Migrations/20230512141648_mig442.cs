using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig442 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DeduccionAnexo4",
                table: "CertificacionesGanancias",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "DeduccionIncrementada",
                table: "CertificacionesGanancias",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "GastosEducacion",
                table: "CertificacionesGanancias",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeduccionAnexo4",
                table: "CertificacionesGanancias");

            migrationBuilder.DropColumn(
                name: "DeduccionIncrementada",
                table: "CertificacionesGanancias");

            migrationBuilder.DropColumn(
                name: "GastosEducacion",
                table: "CertificacionesGanancias");
        }
    }
}
