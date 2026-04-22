using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig382 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Organismos",
                table: "LiquidacionesAnexosDGAF",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Organismos",
                table: "AnexosDGAF",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Organismos",
                table: "LiquidacionesAnexosDGAF");

            migrationBuilder.DropColumn(
                name: "Organismos",
                table: "AnexosDGAF");
        }
    }
}
