using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig325 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ViaticosId",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnviosBNA_ViaticosId",
                table: "EnviosBNA",
                column: "ViaticosId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnviosBNA_ViaticosCabecera_ViaticosId",
                table: "EnviosBNA",
                column: "ViaticosId",
                principalTable: "ViaticosCabecera",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnviosBNA_ViaticosCabecera_ViaticosId",
                table: "EnviosBNA");

            migrationBuilder.DropIndex(
                name: "IX_EnviosBNA_ViaticosId",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "ViaticosId",
                table: "EnviosBNA");
        }
    }
}
