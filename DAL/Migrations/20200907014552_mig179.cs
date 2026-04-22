using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig179 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Imagen",
                table: "Efectos",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "QR",
                table: "Efectos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Token",
                table: "Efectos",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Imagen",
                table: "Efectos");

            migrationBuilder.DropColumn(
                name: "QR",
                table: "Efectos");

            migrationBuilder.DropColumn(
                name: "Token",
                table: "Efectos");
        }
    }
}
