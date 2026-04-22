using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig483 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DiasExtra",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "NoCorrespondeCCD",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiasExtra",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "NoCorrespondeCCD",
                table: "LiquidacionesPersonas");
        }
    }
}
