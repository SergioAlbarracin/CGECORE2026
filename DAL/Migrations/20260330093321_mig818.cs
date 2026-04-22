using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig818 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DocumentoEsidif",
                table: "DocumentosValidacion",
                newName: "Archivo5");

            migrationBuilder.RenameColumn(
                name: "DocumentacionRespaldatoria",
                table: "DocumentosValidacion",
                newName: "Archivo4");

            migrationBuilder.AddColumn<byte[]>(
                name: "Archivo1",
                table: "DocumentosValidacion",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Archivo2",
                table: "DocumentosValidacion",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Archivo3",
                table: "DocumentosValidacion",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Archivo1",
                table: "DocumentosValidacion");

            migrationBuilder.DropColumn(
                name: "Archivo2",
                table: "DocumentosValidacion");

            migrationBuilder.DropColumn(
                name: "Archivo3",
                table: "DocumentosValidacion");

            migrationBuilder.RenameColumn(
                name: "Archivo5",
                table: "DocumentosValidacion",
                newName: "DocumentoEsidif");

            migrationBuilder.RenameColumn(
                name: "Archivo4",
                table: "DocumentosValidacion",
                newName: "DocumentacionRespaldatoria");
        }
    }
}
