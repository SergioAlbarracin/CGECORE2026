using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig63 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CabeceraId",
                table: "PrestamosCertificados",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PrestamosCertificados_CabeceraId",
                table: "PrestamosCertificados",
                column: "CabeceraId");

            migrationBuilder.AddForeignKey(
                name: "FK_PrestamosCertificados_Prestamos_CabeceraId",
                table: "PrestamosCertificados",
                column: "CabeceraId",
                principalTable: "Prestamos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrestamosCertificados_Prestamos_CabeceraId",
                table: "PrestamosCertificados");

            migrationBuilder.DropIndex(
                name: "IX_PrestamosCertificados_CabeceraId",
                table: "PrestamosCertificados");

            migrationBuilder.DropColumn(
                name: "CabeceraId",
                table: "PrestamosCertificados");
        }
    }
}
