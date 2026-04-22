using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig628 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DestinoId",
                table: "PersonasExterior",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonasExterior_DestinoId",
                table: "PersonasExterior",
                column: "DestinoId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasExterior_DestinosSalariosFamiliares_DestinoId",
                table: "PersonasExterior",
                column: "DestinoId",
                principalTable: "DestinosSalariosFamiliares",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasExterior_DestinosSalariosFamiliares_DestinoId",
                table: "PersonasExterior");

            migrationBuilder.DropIndex(
                name: "IX_PersonasExterior_DestinoId",
                table: "PersonasExterior");

            migrationBuilder.DropColumn(
                name: "DestinoId",
                table: "PersonasExterior");
        }
    }
}
