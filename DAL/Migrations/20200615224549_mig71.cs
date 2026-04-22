using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig71 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AlterColumn<int>(
                name: "ModuloId",
                table: "Perfiles",
                nullable: true,
                oldClrType: typeof(int));

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Perfiles_Modulos_ModuloId",
                table: "Perfiles");

            migrationBuilder.AlterColumn<int>(
                name: "ModuloId",
                table: "Perfiles",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Perfiles_Modulos_ModuloId",
                table: "Perfiles",
                column: "ModuloId",
                principalTable: "Modulos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
