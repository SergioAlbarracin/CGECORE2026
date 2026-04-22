using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig425 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Binario",
                table: "LiquidacionesVarias",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeIncapacidad",
                table: "LiquidacionesVarias",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Binario",
                table: "LiquidacionesVarias");

            migrationBuilder.DropColumn(
                name: "PorcentajeIncapacidad",
                table: "LiquidacionesVarias");
        }
    }
}
