using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig252 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "EscalasCabecera",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Observaciones",
                table: "EscalasCabecera",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "EscalasCabecera");

            migrationBuilder.DropColumn(
                name: "Observaciones",
                table: "EscalasCabecera");
        }
    }
}
