using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig579 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Token",
                table: "LiquidacionesPersonas",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesPersonas_Token",
                table: "LiquidacionesPersonas",
                column: "Token");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesPersonas_Token",
                table: "LiquidacionesPersonas");

            migrationBuilder.AlterColumn<string>(
                name: "Token",
                table: "LiquidacionesPersonas",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
