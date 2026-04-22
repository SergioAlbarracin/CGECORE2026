using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig497 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "BinarioEmbargos",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CantidadEM",
                table: "EnviosBNA",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "ImporteEM",
                table: "EnviosBNA",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BinarioEmbargos",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "CantidadEM",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "ImporteEM",
                table: "EnviosBNA");
        }
    }
}
