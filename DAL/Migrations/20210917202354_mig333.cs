using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig333 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ImporteFactura",
                table: "ComprobantesServiciosBasicos",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "NumeroFactura",
                table: "ComprobantesServiciosBasicos",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImporteFactura",
                table: "ComprobantesServiciosBasicos");

            migrationBuilder.DropColumn(
                name: "NumeroFactura",
                table: "ComprobantesServiciosBasicos");
        }
    }
}
