using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig782 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CUIT_2",
                table: "ContratosAlquiler",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CUIT_3",
                table: "ContratosAlquiler",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CUIT_Inmobiliaria",
                table: "ContratosAlquiler",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "DDJJ",
                table: "ContratosAlquiler",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Inmobiliaria",
                table: "ContratosAlquiler",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Locatario_2",
                table: "ContratosAlquiler",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Locatario_3",
                table: "ContratosAlquiler",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CUIT_2",
                table: "ContratosAlquiler");

            migrationBuilder.DropColumn(
                name: "CUIT_3",
                table: "ContratosAlquiler");

            migrationBuilder.DropColumn(
                name: "CUIT_Inmobiliaria",
                table: "ContratosAlquiler");

            migrationBuilder.DropColumn(
                name: "DDJJ",
                table: "ContratosAlquiler");

            migrationBuilder.DropColumn(
                name: "Inmobiliaria",
                table: "ContratosAlquiler");

            migrationBuilder.DropColumn(
                name: "Locatario_2",
                table: "ContratosAlquiler");

            migrationBuilder.DropColumn(
                name: "Locatario_3",
                table: "ContratosAlquiler");
        }
    }
}
