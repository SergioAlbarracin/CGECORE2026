using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig455 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DescripcionEvento",
                table: "PersonasVersiones",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescripcionEvento",
                table: "Personas",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DescripcionEvento",
                table: "PersonasVersiones");

            migrationBuilder.DropColumn(
                name: "DescripcionEvento",
                table: "Personas");
        }
    }
}
