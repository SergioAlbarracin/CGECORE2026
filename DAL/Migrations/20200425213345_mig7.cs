using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig7 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "eMail",
                table: "ULH",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "ComprobanteTransferencia",
                table: "Prestamos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObservacionesTransferencia",
                table: "Prestamos",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "eMail",
                table: "ULH");

            migrationBuilder.DropColumn(
                name: "ComprobanteTransferencia",
                table: "Prestamos");

            migrationBuilder.DropColumn(
                name: "ObservacionesTransferencia",
                table: "Prestamos");
        }
    }
}
