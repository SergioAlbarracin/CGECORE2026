using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig98 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EntidadId",
                table: "PrestamosPrecancelados",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PrestamoCancelarId",
                table: "PrestamosPrecancelados",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_PrestamosPrecancelados_EntidadId",
                table: "PrestamosPrecancelados",
                column: "EntidadId");

            migrationBuilder.AddForeignKey(
                name: "FK_PrestamosPrecancelados_Entidades_EntidadId",
                table: "PrestamosPrecancelados",
                column: "EntidadId",
                principalTable: "Entidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrestamosPrecancelados_Entidades_EntidadId",
                table: "PrestamosPrecancelados");

            migrationBuilder.DropIndex(
                name: "IX_PrestamosPrecancelados_EntidadId",
                table: "PrestamosPrecancelados");

            migrationBuilder.DropColumn(
                name: "EntidadId",
                table: "PrestamosPrecancelados");

            migrationBuilder.DropColumn(
                name: "PrestamoCancelarId",
                table: "PrestamosPrecancelados");
        }
    }
}
