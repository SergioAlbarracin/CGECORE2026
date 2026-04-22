using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig79 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Metodo",
                table: "OpcionesMenu",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OpcionesMenu_Metodo",
                table: "OpcionesMenu",
                column: "Metodo");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OpcionesMenu_Metodo",
                table: "OpcionesMenu");

            migrationBuilder.AlterColumn<string>(
                name: "Metodo",
                table: "OpcionesMenu",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
