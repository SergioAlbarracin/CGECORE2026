using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig694 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Descontado300Ejercicio",
                table: "CertificacionesGanancias",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Reintegrado5300Ejercicio",
                table: "CertificacionesGanancias",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Descontado300Ejercicio",
                table: "CertificacionesGanancias");

            migrationBuilder.DropColumn(
                name: "Reintegrado5300Ejercicio",
                table: "CertificacionesGanancias");
        }
    }
}
