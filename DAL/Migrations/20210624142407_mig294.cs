using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig294 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TokenPersona",
                table: "UAT",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Token",
                table: "UAT",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UAT_FechaHora",
                table: "UAT",
                column: "FechaHora");

            migrationBuilder.CreateIndex(
                name: "IX_UAT_Token",
                table: "UAT",
                column: "Token");

            migrationBuilder.CreateIndex(
                name: "IX_UAT_TokenPersona",
                table: "UAT",
                column: "TokenPersona");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UAT_FechaHora",
                table: "UAT");

            migrationBuilder.DropIndex(
                name: "IX_UAT_Token",
                table: "UAT");

            migrationBuilder.DropIndex(
                name: "IX_UAT_TokenPersona",
                table: "UAT");

            migrationBuilder.AlterColumn<string>(
                name: "TokenPersona",
                table: "UAT",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Token",
                table: "UAT",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
