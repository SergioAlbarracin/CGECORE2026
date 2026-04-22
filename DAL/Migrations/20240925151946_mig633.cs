using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig633 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Whatsapp1",
                table: "ULH",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Whatsapp2",
                table: "ULH",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Whatsapp1",
                table: "ULH");

            migrationBuilder.DropColumn(
                name: "Whatsapp2",
                table: "ULH");
        }
    }
}
