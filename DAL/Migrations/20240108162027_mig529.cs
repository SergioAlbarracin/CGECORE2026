using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig529 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CodigoSIRHU",
                table: "TiposSexo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodigoSIRHU",
                table: "TiposEstadosCiviles",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumeroLoteSIRHU",
                table: "LiquidacionesMensuales",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "NivelEstudiosSIRHUConTitulo",
                table: "Escalafones",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NivelEstudiosSIRHUSinTitulo",
                table: "Escalafones",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CodigoSIRHU",
                table: "TiposSexo");

            migrationBuilder.DropColumn(
                name: "CodigoSIRHU",
                table: "TiposEstadosCiviles");

            migrationBuilder.DropColumn(
                name: "NumeroLoteSIRHU",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "NivelEstudiosSIRHUConTitulo",
                table: "Escalafones");

            migrationBuilder.DropColumn(
                name: "NivelEstudiosSIRHUSinTitulo",
                table: "Escalafones");
        }
    }
}
