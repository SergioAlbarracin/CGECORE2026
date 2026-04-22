using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig182 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Binario",
                table: "Ingresos",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "QRDocumento",
                table: "Ingresos",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Binario",
                table: "Ingresos");

            migrationBuilder.DropColumn(
                name: "QRDocumento",
                table: "Ingresos");
        }
    }
}
