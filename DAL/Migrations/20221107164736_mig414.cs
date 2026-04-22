using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig414 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ULH",
                table: "LiquidacionesAnexosDGAF",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ULH",
                table: "AnexosDGAF",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ULH",
                table: "LiquidacionesAnexosDGAF");

            migrationBuilder.DropColumn(
                name: "ULH",
                table: "AnexosDGAF");
        }
    }
}
