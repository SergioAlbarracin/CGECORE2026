using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig823 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Asistencia",
                table: "ViaticosRenglones",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Mayor",
                table: "ViaticosRenglones",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Menor",
                table: "ViaticosRenglones",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Asistencia",
                table: "ViaticosRenglones");

            migrationBuilder.DropColumn(
                name: "Mayor",
                table: "ViaticosRenglones");

            migrationBuilder.DropColumn(
                name: "Menor",
                table: "ViaticosRenglones");
        }
    }
}
