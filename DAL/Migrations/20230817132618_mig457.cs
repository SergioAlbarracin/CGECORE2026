using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig457 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AnosDescuento",
                table: "Personas",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaReincorporacion",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MesesDescuento",
                table: "Personas",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AnosDescuento",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "FechaReincorporacion",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "MesesDescuento",
                table: "Personas");
        }
    }
}
