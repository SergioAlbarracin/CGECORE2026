using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig464 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Esposa",
                table: "Parentescos",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Hijo",
                table: "Parentescos",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Incapacitado",
                table: "Parentescos",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Esposa",
                table: "Parentescos");

            migrationBuilder.DropColumn(
                name: "Hijo",
                table: "Parentescos");

            migrationBuilder.DropColumn(
                name: "Incapacitado",
                table: "Parentescos");
        }
    }
}
