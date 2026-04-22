using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig522 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Devuelto",
                table: "EnviosBNARenglones",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "EmbargoId",
                table: "EnviosBNARenglones",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnviosBNARenglones_EmbargoId",
                table: "EnviosBNARenglones",
                column: "EmbargoId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnviosBNARenglones_PersonasEmbargos_EmbargoId",
                table: "EnviosBNARenglones",
                column: "EmbargoId",
                principalTable: "PersonasEmbargos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnviosBNARenglones_PersonasEmbargos_EmbargoId",
                table: "EnviosBNARenglones");

            migrationBuilder.DropIndex(
                name: "IX_EnviosBNARenglones_EmbargoId",
                table: "EnviosBNARenglones");

            migrationBuilder.DropColumn(
                name: "Devuelto",
                table: "EnviosBNARenglones");

            migrationBuilder.DropColumn(
                name: "EmbargoId",
                table: "EnviosBNARenglones");
        }
    }
}
