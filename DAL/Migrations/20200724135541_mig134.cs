using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig134 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NombreDependencia",
                table: "DatosBNA",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreOrganismo",
                table: "DatosBNA",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NombreDependencia",
                table: "DatosBNA");

            migrationBuilder.DropColumn(
                name: "NombreOrganismo",
                table: "DatosBNA");
        }
    }
}
