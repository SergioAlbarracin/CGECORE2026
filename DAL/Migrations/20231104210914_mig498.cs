using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig498 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Embargos",
                table: "EnviosBNARenglones",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Haberes",
                table: "EnviosBNARenglones",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Embargos",
                table: "EnviosBNARenglones");

            migrationBuilder.DropColumn(
                name: "Haberes",
                table: "EnviosBNARenglones");
        }
    }
}
