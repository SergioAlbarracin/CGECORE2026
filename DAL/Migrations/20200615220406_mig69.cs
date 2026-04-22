using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig69 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Icono",
                table: "SubMenues",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Icono",
                table: "OpcionesMenu",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Metodo",
                table: "OpcionesMenu",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Icono",
                table: "SubMenues");

            migrationBuilder.DropColumn(
                name: "Icono",
                table: "OpcionesMenu");

            migrationBuilder.DropColumn(
                name: "Metodo",
                table: "OpcionesMenu");
        }
    }
}
