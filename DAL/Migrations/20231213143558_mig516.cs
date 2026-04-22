using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig516 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TokenRecupero",
                table: "Personas",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TokenRecupero",
                table: "Personas");
        }
    }
}
