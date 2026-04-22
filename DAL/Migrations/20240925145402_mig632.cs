using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig632 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaExpiraTokenAutorizacion",
                table: "Prestamos",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "SolicitudCorreccion",
                table: "Prestamos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TokenAutorizacionULH",
                table: "Prestamos",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaExpiraTokenAutorizacion",
                table: "Prestamos");

            migrationBuilder.DropColumn(
                name: "SolicitudCorreccion",
                table: "Prestamos");

            migrationBuilder.DropColumn(
                name: "TokenAutorizacionULH",
                table: "Prestamos");
        }
    }
}
