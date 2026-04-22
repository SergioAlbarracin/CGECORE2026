using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig648 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "BinarioGT6",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CantidadGT6",
                table: "EnviosBNA",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "ImporteGT6",
                table: "EnviosBNA",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BinarioGT6",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "CantidadGT6",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "ImporteGT6",
                table: "EnviosBNA");
        }
    }
}
