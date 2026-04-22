using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig30 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "IdaDias",
                table: "ViaticosRenglones",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "PermanenciaDias",
                table: "ViaticosRenglones",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "VueltaDias",
                table: "ViaticosRenglones",
                nullable: false,
                defaultValue: 0.0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdaDias",
                table: "ViaticosRenglones");

            migrationBuilder.DropColumn(
                name: "PermanenciaDias",
                table: "ViaticosRenglones");

            migrationBuilder.DropColumn(
                name: "VueltaDias",
                table: "ViaticosRenglones");
        }
    }
}
