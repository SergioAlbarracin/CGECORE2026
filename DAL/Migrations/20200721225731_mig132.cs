using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig132 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "BinarioAprobado",
                table: "RendicionViaticos",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "QRAprobado",
                table: "RendicionViaticos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TokenAprobado",
                table: "RendicionViaticos",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BinarioAprobado",
                table: "RendicionViaticos");

            migrationBuilder.DropColumn(
                name: "QRAprobado",
                table: "RendicionViaticos");

            migrationBuilder.DropColumn(
                name: "TokenAprobado",
                table: "RendicionViaticos");
        }
    }
}
