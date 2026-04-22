using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig94 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Calle",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodigoPostal",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FAX",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaIngreso",
                table: "Personas",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Localidad",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Numero",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProvinciaId",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personas_ProvinciaId",
                table: "Personas",
                column: "ProvinciaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_Provincias_ProvinciaId",
                table: "Personas",
                column: "ProvinciaId",
                principalTable: "Provincias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_Provincias_ProvinciaId",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_ProvinciaId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "Calle",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "CodigoPostal",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "FAX",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "FechaIngreso",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "Localidad",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "Numero",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "ProvinciaId",
                table: "Personas");
        }
    }
}
