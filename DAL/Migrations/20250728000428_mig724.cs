using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig724 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "DeviceIAId",
                table: "Personas",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personas_DeviceIAId",
                table: "Personas",
                column: "DeviceIAId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Personas_DeviceIAId",
                table: "Personas");

            migrationBuilder.AlterColumn<string>(
                name: "DeviceIAId",
                table: "Personas",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
