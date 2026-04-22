using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig314 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AmparoFamiliar",
                table: "PersonasSeguros",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Conyuge",
                table: "PersonasSeguros",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AmparoFamiliar",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "Conyuge",
                table: "PersonasSeguros");
        }
    }
}
