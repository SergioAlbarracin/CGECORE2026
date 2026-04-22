using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig215 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Baja",
                table: "RecibosAlquiler",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ReciboAparte",
                table: "ConceptosHaberes",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Baja",
                table: "RecibosAlquiler");

            migrationBuilder.DropColumn(
                name: "ReciboAparte",
                table: "ConceptosHaberes");
        }
    }
}
