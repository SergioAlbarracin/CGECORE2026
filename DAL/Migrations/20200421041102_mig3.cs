using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CBU",
                table: "Prestamos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CBU",
                table: "Personas",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CBU",
                table: "Prestamos");

            migrationBuilder.DropColumn(
                name: "CBU",
                table: "Personas");
        }
    }
}
