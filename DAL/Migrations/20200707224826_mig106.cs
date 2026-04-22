using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig106 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Binario",
                table: "ViaticosCabecera");

            migrationBuilder.DropColumn(
                name: "QR",
                table: "ViaticosCabecera");

            migrationBuilder.DropColumn(
                name: "Token",
                table: "ViaticosCabecera");

            migrationBuilder.AddColumn<byte[]>(
                name: "Binario",
                table: "RendicionViaticos",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "QR",
                table: "RendicionViaticos",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Binario",
                table: "RendicionViaticos");

            migrationBuilder.DropColumn(
                name: "QR",
                table: "RendicionViaticos");

            migrationBuilder.AddColumn<byte[]>(
                name: "Binario",
                table: "ViaticosCabecera",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "QR",
                table: "ViaticosCabecera",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Token",
                table: "ViaticosCabecera",
                nullable: true);
        }
    }
}
