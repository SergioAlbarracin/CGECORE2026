using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig51 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DNIError",
                table: "DescuentosMensualesRenglones",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LineaError",
                table: "DescuentosMensualesRenglones",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DNIError",
                table: "DescuentosMensualesRenglones");

            migrationBuilder.DropColumn(
                name: "LineaError",
                table: "DescuentosMensualesRenglones");
        }
    }
}
