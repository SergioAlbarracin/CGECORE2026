using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig610 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PagoACuentaArt8",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PagoACuentaArt8",
                table: "CertificacionesGanancias",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PagoACuentaArt8",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "PagoACuentaArt8",
                table: "CertificacionesGanancias");
        }
    }
}
