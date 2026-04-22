using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig450 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DGP",
                table: "LiquidacionesAnexosDGAF",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "DGP",
                table: "AnexosDGAF",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DGP",
                table: "LiquidacionesAnexosDGAF");

            migrationBuilder.DropColumn(
                name: "DGP",
                table: "AnexosDGAF");
        }
    }
}
