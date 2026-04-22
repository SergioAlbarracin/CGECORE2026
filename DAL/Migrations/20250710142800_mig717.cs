using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig717 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DesdeAntartico",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DesdeBeneficioLey20965",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "HastaAntartico",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "HastaBeneficioLey20965",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroResolucionAntartico",
                table: "Personas",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DesdeAntartico",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "DesdeBeneficioLey20965",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "HastaAntartico",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "HastaBeneficioLey20965",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "NumeroResolucionAntartico",
                table: "Personas");
        }
    }
}
