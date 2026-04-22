using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig60 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "LegajoElectronico",
                table: "Prestamos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Antiguedad",
                table: "Personas",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LegajoElectronico",
                table: "Prestamos");

            migrationBuilder.DropColumn(
                name: "Antiguedad",
                table: "Personas");
        }
    }
}
