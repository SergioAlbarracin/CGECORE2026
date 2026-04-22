using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig686 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImporteCargo",
                table: "LiquidacionesPersonas",
                newName: "ImporteDelCargo");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImporteDelCargo",
                table: "LiquidacionesPersonas",
                newName: "ImporteCargo");
        }
    }
}
