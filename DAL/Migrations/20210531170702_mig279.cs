using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig279 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CambioSucursal",
                table: "TiposEnvios",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FechaCompensacion",
                table: "EnviosBNA",
                nullable: true,
                oldClrType: typeof(DateTime));

            migrationBuilder.AddColumn<DateTime>(
                name: "Fecha",
                table: "EnviosBNA",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "EnviosBNA",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CambioSucursal",
                table: "TiposEnvios");

            migrationBuilder.DropColumn(
                name: "Fecha",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "EnviosBNA");

            migrationBuilder.AlterColumn<DateTime>(
                name: "FechaCompensacion",
                table: "EnviosBNA",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldNullable: true);
        }
    }
}
