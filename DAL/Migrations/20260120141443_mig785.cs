using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig785 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "ActaCareceVivienda",
                table: "ContratosAlquiler",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "ComprobantePrimerPago",
                table: "ContratosAlquiler",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActaCareceVivienda",
                table: "ContratosAlquiler");

            migrationBuilder.DropColumn(
                name: "ComprobantePrimerPago",
                table: "ContratosAlquiler");
        }
    }
}
