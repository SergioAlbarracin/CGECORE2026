using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig400 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DesdeOrigen",
                table: "PersonasConceptos",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "HastaOrigen",
                table: "PersonasConceptos",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DesdeOrigen",
                table: "PersonasConceptos");

            migrationBuilder.DropColumn(
                name: "HastaOrigen",
                table: "PersonasConceptos");
        }
    }
}
