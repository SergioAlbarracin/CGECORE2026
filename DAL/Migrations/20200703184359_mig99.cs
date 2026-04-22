using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig99 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrestamosPrecancelados_Entidades_EntidadId",
                table: "PrestamosPrecancelados");

            migrationBuilder.DropColumn(
                name: "PrestamoCancelarId",
                table: "PrestamosPrecancelados");

            migrationBuilder.RenameColumn(
                name: "EntidadId",
                table: "PrestamosPrecancelados",
                newName: "PrestamoCancelaId");

            migrationBuilder.RenameIndex(
                name: "IX_PrestamosPrecancelados_EntidadId",
                table: "PrestamosPrecancelados",
                newName: "IX_PrestamosPrecancelados_PrestamoCancelaId");

            migrationBuilder.AddForeignKey(
                name: "FK_PrestamosPrecancelados_Prestamos_PrestamoCancelaId",
                table: "PrestamosPrecancelados",
                column: "PrestamoCancelaId",
                principalTable: "Prestamos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrestamosPrecancelados_Prestamos_PrestamoCancelaId",
                table: "PrestamosPrecancelados");

            migrationBuilder.RenameColumn(
                name: "PrestamoCancelaId",
                table: "PrestamosPrecancelados",
                newName: "EntidadId");

            migrationBuilder.RenameIndex(
                name: "IX_PrestamosPrecancelados_PrestamoCancelaId",
                table: "PrestamosPrecancelados",
                newName: "IX_PrestamosPrecancelados_EntidadId");

            migrationBuilder.AddColumn<int>(
                name: "PrestamoCancelarId",
                table: "PrestamosPrecancelados",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_PrestamosPrecancelados_Entidades_EntidadId",
                table: "PrestamosPrecancelados",
                column: "EntidadId",
                principalTable: "Entidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
