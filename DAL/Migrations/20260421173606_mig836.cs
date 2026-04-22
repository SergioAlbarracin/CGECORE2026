using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig836 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_EscalasAlquileres_Desde",
                table: "EscalasAlquileres",
                column: "Desde");

            migrationBuilder.CreateIndex(
                name: "IX_EscalasAlquileres_Hasta",
                table: "EscalasAlquileres",
                column: "Hasta");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EscalasAlquileres_Desde",
                table: "EscalasAlquileres");

            migrationBuilder.DropIndex(
                name: "IX_EscalasAlquileres_Hasta",
                table: "EscalasAlquileres");
        }
    }
}
