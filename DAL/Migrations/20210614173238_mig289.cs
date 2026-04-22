using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig289 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaPagoGT",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LeyendaNotas",
                table: "Ejercicios",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaPagoGT",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "LeyendaNotas",
                table: "Ejercicios");
        }
    }
}
