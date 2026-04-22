using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig617 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEnviado",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaRendido",
                table: "EnviosBNA",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaEnviado",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "FechaRendido",
                table: "EnviosBNA");
        }
    }
}
