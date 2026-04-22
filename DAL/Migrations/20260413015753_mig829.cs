using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig829 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DGSAprobacion",
                table: "TipoDocumentoViatico",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "DGSElevacion",
                table: "TipoDocumentoViatico",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "DGSPlanilla",
                table: "TipoDocumentoViatico",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DGSAprobacion",
                table: "TipoDocumentoViatico");

            migrationBuilder.DropColumn(
                name: "DGSElevacion",
                table: "TipoDocumentoViatico");

            migrationBuilder.DropColumn(
                name: "DGSPlanilla",
                table: "TipoDocumentoViatico");
        }
    }
}
