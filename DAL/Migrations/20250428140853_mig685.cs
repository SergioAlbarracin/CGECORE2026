using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig685 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImporteCargo",
                table: "LiquidacionesPersonas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoCargo",
                table: "LiquidacionesPersonas",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImporteCargo",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "MotivoCargo",
                table: "LiquidacionesPersonas");
        }
    }
}
