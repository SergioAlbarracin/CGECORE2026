using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig411 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEgreso",
                table: "PersonasVersiones",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEgreso",
                table: "Personas",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaEgreso",
                table: "PersonasVersiones");

            migrationBuilder.DropColumn(
                name: "FechaEgreso",
                table: "Personas");
        }
    }
}
