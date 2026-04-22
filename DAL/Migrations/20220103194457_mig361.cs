using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig361 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Actividad",
                table: "Unidades",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FuenteFinanciamiento",
                table: "Unidades",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Programa",
                table: "Unidades",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Actividad",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "FuenteFinanciamiento",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "Programa",
                table: "Unidades");
        }
    }
}
