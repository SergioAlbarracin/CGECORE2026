using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig590 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NombreArchivoDocumentacionRespaldatoria",
                table: "CertificadoEfectivizacionTraslado",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NombreArchivoDocumentacionRespaldatoria",
                table: "CertificadoEfectivizacionTraslado");
        }
    }
}
