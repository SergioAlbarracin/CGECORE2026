using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig386 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CodigoIAF",
                table: "TiposBajas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodigoIAF",
                table: "Provincias",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodigoIAFOficiales",
                table: "ArmasEspecialidades",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodigoIAFSuboficiales",
                table: "ArmasEspecialidades",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CodigoIAF",
                table: "TiposBajas");

            migrationBuilder.DropColumn(
                name: "CodigoIAF",
                table: "Provincias");

            migrationBuilder.DropColumn(
                name: "CodigoIAFOficiales",
                table: "ArmasEspecialidades");

            migrationBuilder.DropColumn(
                name: "CodigoIAFSuboficiales",
                table: "ArmasEspecialidades");
        }
    }
}
