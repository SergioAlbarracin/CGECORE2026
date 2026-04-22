using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig302 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "QR",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Token",
                table: "PersonasSeguros",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QR",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "Token",
                table: "PersonasSeguros");
        }
    }
}
