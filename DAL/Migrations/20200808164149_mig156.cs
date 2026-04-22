using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig156 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Device",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeviceEnrolado",
                table: "Personas",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Device",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "DeviceEnrolado",
                table: "Personas");
        }
    }
}
