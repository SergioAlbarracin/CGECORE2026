using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig619 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "EnviadoPorId",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "RendidaPorId",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnviosBNA_EnviadoPorId",
                table: "EnviosBNA",
                column: "EnviadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_EnviosBNA_RendidaPorId",
                table: "EnviosBNA",
                column: "RendidaPorId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnviosBNA_Personas_EnviadoPorId",
                table: "EnviosBNA",
                column: "EnviadoPorId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnviosBNA_Personas_RendidaPorId",
                table: "EnviosBNA",
                column: "RendidaPorId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnviosBNA_Personas_EnviadoPorId",
                table: "EnviosBNA");

            migrationBuilder.DropForeignKey(
                name: "FK_EnviosBNA_Personas_RendidaPorId",
                table: "EnviosBNA");

            migrationBuilder.DropIndex(
                name: "IX_EnviosBNA_EnviadoPorId",
                table: "EnviosBNA");

            migrationBuilder.DropIndex(
                name: "IX_EnviosBNA_RendidaPorId",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "EnviadoPorId",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "RendidaPorId",
                table: "EnviosBNA");
        }
    }
}
