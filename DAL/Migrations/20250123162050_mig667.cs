using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig667 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Total",
                table: "liquidacionesJuiciosRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Expediente",
                table: "liquidacionesJuiciosCabecera",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "liquidacionesJuiciosCabecera",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Total",
                table: "liquidacionesJuiciosRenglones");

            migrationBuilder.DropColumn(
                name: "Expediente",
                table: "liquidacionesJuiciosCabecera");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "liquidacionesJuiciosCabecera");
        }
    }
}
