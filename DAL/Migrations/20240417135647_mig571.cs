using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig571 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_PresentacionesGanancias_NumeroPresentacion",
                table: "PresentacionesGanancias",
                column: "NumeroPresentacion");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PresentacionesGanancias_NumeroPresentacion",
                table: "PresentacionesGanancias");
        }
    }
}
