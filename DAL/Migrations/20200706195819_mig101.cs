using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig101 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Descripcion",
                table: "RendicionViaticos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Token",
                table: "RendicionViaticos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ConvenioOriginalId",
                table: "Prestamos",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ImporteCuotaSocial",
                table: "OpcionesPrestamos",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_ConvenioOriginalId",
                table: "Prestamos",
                column: "ConvenioOriginalId");

            migrationBuilder.AddForeignKey(
                name: "FK_Prestamos_Prestamos_ConvenioOriginalId",
                table: "Prestamos",
                column: "ConvenioOriginalId",
                principalTable: "Prestamos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Prestamos_Prestamos_ConvenioOriginalId",
                table: "Prestamos");

            migrationBuilder.DropIndex(
                name: "IX_Prestamos_ConvenioOriginalId",
                table: "Prestamos");

            migrationBuilder.DropColumn(
                name: "Descripcion",
                table: "RendicionViaticos");

            migrationBuilder.DropColumn(
                name: "Token",
                table: "RendicionViaticos");

            migrationBuilder.DropColumn(
                name: "ConvenioOriginalId",
                table: "Prestamos");

            migrationBuilder.DropColumn(
                name: "ImporteCuotaSocial",
                table: "OpcionesPrestamos");
        }
    }
}
