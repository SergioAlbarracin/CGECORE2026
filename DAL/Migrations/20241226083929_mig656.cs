using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig656 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Devengado",
                table: "SolicitudesPresupuestariasRenglones",
                newName: "DevengadoMes3");

            migrationBuilder.AddColumn<decimal>(
                name: "DevengadoMes1",
                table: "SolicitudesPresupuestariasRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "DevengadoMes2",
                table: "SolicitudesPresupuestariasRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "IPPId",
                table: "SolicitudesPresupuestariasRenglones",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesPresupuestariasRenglones_IPPId",
                table: "SolicitudesPresupuestariasRenglones",
                column: "IPPId");

            migrationBuilder.AddForeignKey(
                name: "FK_SolicitudesPresupuestariasRenglones_ClasificadorGastos_IPPId",
                table: "SolicitudesPresupuestariasRenglones",
                column: "IPPId",
                principalTable: "ClasificadorGastos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SolicitudesPresupuestariasRenglones_ClasificadorGastos_IPPId",
                table: "SolicitudesPresupuestariasRenglones");

            migrationBuilder.DropIndex(
                name: "IX_SolicitudesPresupuestariasRenglones_IPPId",
                table: "SolicitudesPresupuestariasRenglones");

            migrationBuilder.DropColumn(
                name: "DevengadoMes1",
                table: "SolicitudesPresupuestariasRenglones");

            migrationBuilder.DropColumn(
                name: "DevengadoMes2",
                table: "SolicitudesPresupuestariasRenglones");

            migrationBuilder.DropColumn(
                name: "IPPId",
                table: "SolicitudesPresupuestariasRenglones");

            migrationBuilder.RenameColumn(
                name: "DevengadoMes3",
                table: "SolicitudesPresupuestariasRenglones",
                newName: "Devengado");
        }
    }
}
