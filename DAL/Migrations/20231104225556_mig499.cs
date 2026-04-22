using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig499 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCompensacionEM",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEM",
                table: "EnviosBNA",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaPagoEM",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumerosSIDIFEM",
                table: "EnviosBNA",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaCompensacionEM",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "FechaEM",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "FechaPagoEM",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "NumerosSIDIFEM",
                table: "EnviosBNA");
        }
    }
}
