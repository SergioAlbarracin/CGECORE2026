using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig744 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Contrato1raHoja",
                table: "PersonasContratosAlquiler",
                newName: "ContratoBinario");

            migrationBuilder.AddColumn<bool>(
                name: "Liceo",
                table: "Unidades",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "AprobadoDesde",
                table: "PersonasContratosAlquiler",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AprobadoHasta",
                table: "PersonasContratosAlquiler",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Liceo",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "AprobadoDesde",
                table: "PersonasContratosAlquiler");

            migrationBuilder.DropColumn(
                name: "AprobadoHasta",
                table: "PersonasContratosAlquiler");

            migrationBuilder.RenameColumn(
                name: "ContratoBinario",
                table: "PersonasContratosAlquiler",
                newName: "Contrato1raHoja");
        }
    }
}
