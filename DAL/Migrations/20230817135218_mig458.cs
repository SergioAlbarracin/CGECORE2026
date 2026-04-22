using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig458 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AnosDescuento",
                table: "PersonasVersiones",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaReincorporacion",
                table: "PersonasVersiones",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MesesDescuento",
                table: "PersonasVersiones",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AnosDescuento",
                table: "PersonasVersiones");

            migrationBuilder.DropColumn(
                name: "FechaReincorporacion",
                table: "PersonasVersiones");

            migrationBuilder.DropColumn(
                name: "MesesDescuento",
                table: "PersonasVersiones");
        }
    }
}
