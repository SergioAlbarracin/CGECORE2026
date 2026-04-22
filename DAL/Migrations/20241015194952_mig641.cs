using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig641 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SucursalId",
                table: "PersonasCuentasHistorial",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonasCuentasHistorial_SucursalId",
                table: "PersonasCuentasHistorial",
                column: "SucursalId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasCuentasHistorial_SucursalesBNA_SucursalId",
                table: "PersonasCuentasHistorial",
                column: "SucursalId",
                principalTable: "SucursalesBNA",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasCuentasHistorial_SucursalesBNA_SucursalId",
                table: "PersonasCuentasHistorial");

            migrationBuilder.DropIndex(
                name: "IX_PersonasCuentasHistorial_SucursalId",
                table: "PersonasCuentasHistorial");

            migrationBuilder.DropColumn(
                name: "SucursalId",
                table: "PersonasCuentasHistorial");
        }
    }
}
