using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig74 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ModuloId",
                table: "Perfiles");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ModuloId",
                table: "Perfiles",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Perfiles_ModuloId",
                table: "Perfiles",
                column: "ModuloId");

            migrationBuilder.AddForeignKey(
                name: "FK_Perfiles_Modulos_ModuloId",
                table: "Perfiles",
                column: "ModuloId",
                principalTable: "Modulos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
