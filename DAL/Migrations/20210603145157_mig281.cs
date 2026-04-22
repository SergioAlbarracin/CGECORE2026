using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig281 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "BinarioAltas",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "BinarioBajas",
                table: "EnviosBNA",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BinarioAltas",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "BinarioBajas",
                table: "EnviosBNA");
        }
    }
}
