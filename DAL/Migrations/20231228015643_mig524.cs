using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig524 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "BinarioGT4",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CantidadGT4",
                table: "EnviosBNA",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "ImporteGT4",
                table: "EnviosBNA",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BinarioGT4",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "CantidadGT4",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "ImporteGT4",
                table: "EnviosBNA");
        }
    }
}
