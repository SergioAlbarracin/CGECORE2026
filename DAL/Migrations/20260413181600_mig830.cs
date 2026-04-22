using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig830 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MotivoNoApruebaRenglon",
                table: "ViaticosRenglones",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NoApruebaRenglon",
                table: "ViaticosRenglones",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MotivoNoApruebaRenglon",
                table: "ViaticosRenglones");

            migrationBuilder.DropColumn(
                name: "NoApruebaRenglon",
                table: "ViaticosRenglones");
        }
    }
}
