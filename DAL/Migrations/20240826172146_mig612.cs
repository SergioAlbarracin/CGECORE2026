using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig612 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NombreDGP",
                table: "Parentescos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreDGP",
                table: "NivelesEscolaridad",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NombreDGP",
                table: "Parentescos");

            migrationBuilder.DropColumn(
                name: "NombreDGP",
                table: "NivelesEscolaridad");
        }
    }
}
