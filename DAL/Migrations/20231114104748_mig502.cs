using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig502 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Articulo62",
                table: "Personas",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DesdeArticulo62",
                table: "Personas",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "HastaArticulo62",
                table: "Personas",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "NumeroResolucionArticulo62",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeArt62",
                table: "Categorias",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Articulo62",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "DesdeArticulo62",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "HastaArticulo62",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "NumeroResolucionArticulo62",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "PorcentajeArt62",
                table: "Categorias");
        }
    }
}
