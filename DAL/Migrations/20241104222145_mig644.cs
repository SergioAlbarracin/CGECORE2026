using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig644 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LineaWP",
                table: "DatosBNA",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TokenWP",
                table: "DatosBNA",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LineaWP",
                table: "DatosBNA");

            migrationBuilder.DropColumn(
                name: "TokenWP",
                table: "DatosBNA");
        }
    }
}
