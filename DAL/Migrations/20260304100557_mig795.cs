using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig795 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Comision",
                table: "Personas",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Disponibidad",
                table: "Personas",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LicenciaDesde",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LicenciaHasta",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Pasiva",
                table: "Personas",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Comision",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "Disponibidad",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "LicenciaDesde",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "LicenciaHasta",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "Pasiva",
                table: "Personas");
        }
    }
}
