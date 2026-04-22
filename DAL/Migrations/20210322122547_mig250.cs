using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig250 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Archivo",
                table: "Avisos",
                newName: "Archivo2");

            migrationBuilder.AddColumn<byte[]>(
                name: "Archivo1",
                table: "Avisos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreArchivo1",
                table: "Avisos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreArchivo2",
                table: "Avisos",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Persiste",
                table: "Avisos",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Archivo1",
                table: "Avisos");

            migrationBuilder.DropColumn(
                name: "NombreArchivo1",
                table: "Avisos");

            migrationBuilder.DropColumn(
                name: "NombreArchivo2",
                table: "Avisos");

            migrationBuilder.DropColumn(
                name: "Persiste",
                table: "Avisos");

            migrationBuilder.RenameColumn(
                name: "Archivo2",
                table: "Avisos",
                newName: "Archivo");
        }
    }
}
