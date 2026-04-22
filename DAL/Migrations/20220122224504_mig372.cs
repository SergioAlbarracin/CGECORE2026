using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig372 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Civil",
                table: "Escalafones",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Contratado",
                table: "Escalafones",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Militar",
                table: "Escalafones",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Permanente",
                table: "Escalafones",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Temporal",
                table: "Escalafones",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Civil",
                table: "Escalafones");

            migrationBuilder.DropColumn(
                name: "Contratado",
                table: "Escalafones");

            migrationBuilder.DropColumn(
                name: "Militar",
                table: "Escalafones");

            migrationBuilder.DropColumn(
                name: "Permanente",
                table: "Escalafones");

            migrationBuilder.DropColumn(
                name: "Temporal",
                table: "Escalafones");
        }
    }
}
