using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig799 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Cancelado",
                table: "ContratosAlquiler",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoCancelado",
                table: "ContratosAlquiler",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cancelado",
                table: "ContratosAlquiler");

            migrationBuilder.DropColumn(
                name: "MotivoCancelado",
                table: "ContratosAlquiler");
        }
    }
}
