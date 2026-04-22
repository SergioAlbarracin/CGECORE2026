using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig20 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Localizacion",
                table: "SucursalesBNA",
                newName: "Longitud");

            migrationBuilder.AddColumn<string>(
                name: "Latitud",
                table: "SucursalesBNA",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitud",
                table: "SucursalesBNA");

            migrationBuilder.RenameColumn(
                name: "Longitud",
                table: "SucursalesBNA",
                newName: "Localizacion");
        }
    }
}
