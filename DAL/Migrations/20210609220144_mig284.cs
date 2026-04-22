using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig284 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReenvioDeId",
                table: "EnviosBNARenglones",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "BinarioTR",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaFinalTR",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaInicioTR",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumerosSIDIF",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnviosBNARenglones_ReenvioDeId",
                table: "EnviosBNARenglones",
                column: "ReenvioDeId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnviosBNARenglones_EnviosBNARenglones_ReenvioDeId",
                table: "EnviosBNARenglones",
                column: "ReenvioDeId",
                principalTable: "EnviosBNARenglones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnviosBNARenglones_EnviosBNARenglones_ReenvioDeId",
                table: "EnviosBNARenglones");

            migrationBuilder.DropIndex(
                name: "IX_EnviosBNARenglones_ReenvioDeId",
                table: "EnviosBNARenglones");

            migrationBuilder.DropColumn(
                name: "ReenvioDeId",
                table: "EnviosBNARenglones");

            migrationBuilder.DropColumn(
                name: "BinarioTR",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "FechaFinalTR",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "FechaInicioTR",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "NumerosSIDIF",
                table: "EnviosBNA");
        }
    }
}
