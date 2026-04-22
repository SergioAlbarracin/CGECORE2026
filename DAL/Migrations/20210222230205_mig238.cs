using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig238 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DGAF",
                table: "LiquidacionesAnexosDGAF",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "DPTO",
                table: "LiquidacionesAnexosDGAF",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DGAF",
                table: "LiquidacionesAnexosDGAF");

            migrationBuilder.DropColumn(
                name: "DPTO",
                table: "LiquidacionesAnexosDGAF");
        }
    }
}
