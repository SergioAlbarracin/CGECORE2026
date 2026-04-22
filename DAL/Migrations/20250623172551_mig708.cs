using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig708 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EjercicioOP",
                table: "LiquidacionesVarias",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEnvioDivGastos",
                table: "LiquidacionesVarias",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEnvioEquipoBanco",
                table: "LiquidacionesVarias",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaOP",
                table: "LiquidacionesVarias",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumeroOP",
                table: "LiquidacionesVarias",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EjercicioOP",
                table: "LiquidacionesVarias");

            migrationBuilder.DropColumn(
                name: "FechaEnvioDivGastos",
                table: "LiquidacionesVarias");

            migrationBuilder.DropColumn(
                name: "FechaEnvioEquipoBanco",
                table: "LiquidacionesVarias");

            migrationBuilder.DropColumn(
                name: "FechaOP",
                table: "LiquidacionesVarias");

            migrationBuilder.DropColumn(
                name: "NumeroOP",
                table: "LiquidacionesVarias");
        }
    }
}
