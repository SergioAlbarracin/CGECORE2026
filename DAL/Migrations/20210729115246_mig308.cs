using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig308 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HashQR",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "QR",
                table: "EnviosBNA",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HashQR",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "QR",
                table: "EnviosBNA");
        }
    }
}
