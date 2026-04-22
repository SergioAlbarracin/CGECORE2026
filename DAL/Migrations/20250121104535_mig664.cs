using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig664 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Telefono",
                table: "SAF",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "eMail",
                table: "SAF",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Telefono",
                table: "SAF");

            migrationBuilder.DropColumn(
                name: "eMail",
                table: "SAF");
        }
    }
}
