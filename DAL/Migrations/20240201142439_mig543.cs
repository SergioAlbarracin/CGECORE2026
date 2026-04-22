using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig543 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Seleccionable",
                table: "TiposEnvios",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Tesoreria",
                table: "TiposEnvios",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CBUTesoreria",
                table: "DatosBNA",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConvnioTesoreria",
                table: "DatosBNA",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Seleccionable",
                table: "TiposEnvios");

            migrationBuilder.DropColumn(
                name: "Tesoreria",
                table: "TiposEnvios");

            migrationBuilder.DropColumn(
                name: "CBUTesoreria",
                table: "DatosBNA");

            migrationBuilder.DropColumn(
                name: "ConvnioTesoreria",
                table: "DatosBNA");
        }
    }
}
