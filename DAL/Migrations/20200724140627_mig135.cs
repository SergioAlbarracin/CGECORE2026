using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig135 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CredencialReportes",
                table: "DatosBNA",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "URLReportes",
                table: "DatosBNA",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UsuarioReportes",
                table: "DatosBNA",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CredencialReportes",
                table: "DatosBNA");

            migrationBuilder.DropColumn(
                name: "URLReportes",
                table: "DatosBNA");

            migrationBuilder.DropColumn(
                name: "UsuarioReportes",
                table: "DatosBNA");
        }
    }
}
