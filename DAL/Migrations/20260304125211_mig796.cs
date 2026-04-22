using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig796 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Comision",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "Disponibidad",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "Pasiva",
                table: "Personas");

            migrationBuilder.AddColumn<DateTime>(
                name: "ComisionDesde",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ComisionHasta",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DisponibidadHasta",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DisponibilidadDesde",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PasivaHasta",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PasivadDesde",
                table: "Personas",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ComisionDesde",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "ComisionHasta",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "DisponibidadHasta",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "DisponibilidadDesde",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "PasivaHasta",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "PasivadDesde",
                table: "Personas");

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

            migrationBuilder.AddColumn<bool>(
                name: "Pasiva",
                table: "Personas",
                nullable: false,
                defaultValue: false);
        }
    }
}
