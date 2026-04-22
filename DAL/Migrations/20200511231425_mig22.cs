using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig22 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CodigoPostal",
                table: "SucursalesBNA",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Telefono",
                table: "SucursalesBNA",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CuentaBNA",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SucursalBNAId",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personas_SucursalBNAId",
                table: "Personas",
                column: "SucursalBNAId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_SucursalesBNA_SucursalBNAId",
                table: "Personas",
                column: "SucursalBNAId",
                principalTable: "SucursalesBNA",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_SucursalesBNA_SucursalBNAId",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_SucursalBNAId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "CodigoPostal",
                table: "SucursalesBNA");

            migrationBuilder.DropColumn(
                name: "Telefono",
                table: "SucursalesBNA");

            migrationBuilder.DropColumn(
                name: "CuentaBNA",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "SucursalBNAId",
                table: "Personas");
        }
    }
}
