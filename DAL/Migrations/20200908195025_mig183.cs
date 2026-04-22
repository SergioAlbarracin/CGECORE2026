using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig183 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "BinarioOfPers",
                table: "LiquidacionesULH",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "QROfPers",
                table: "LiquidacionesULH",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TokenOfPers",
                table: "LiquidacionesULH",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BinarioOfPers",
                table: "LiquidacionesULH");

            migrationBuilder.DropColumn(
                name: "QROfPers",
                table: "LiquidacionesULH");

            migrationBuilder.DropColumn(
                name: "TokenOfPers",
                table: "LiquidacionesULH");
        }
    }
}
