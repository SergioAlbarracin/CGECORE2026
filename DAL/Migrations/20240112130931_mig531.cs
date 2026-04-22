using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig531 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Fecha",
                table: "TiposTitulos");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "TiposTitulos");

            migrationBuilder.DropColumn(
                name: "Instituto",
                table: "TiposTitulos");

            migrationBuilder.AddColumn<DateTime>(
                name: "Fecha",
                table: "PersonasTitulos",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "PersonasTitulos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Instituto",
                table: "PersonasTitulos",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Fecha",
                table: "PersonasTitulos");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "PersonasTitulos");

            migrationBuilder.DropColumn(
                name: "Instituto",
                table: "PersonasTitulos");

            migrationBuilder.AddColumn<DateTime>(
                name: "Fecha",
                table: "TiposTitulos",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "TiposTitulos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Instituto",
                table: "TiposTitulos",
                nullable: true);
        }
    }
}
