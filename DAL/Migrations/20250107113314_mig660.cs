using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig660 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "RechazadoFecha",
                table: "SolicitudesPresupuestarias",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "RechazadoPorId",
                table: "SolicitudesPresupuestarias",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesPresupuestarias_RechazadoPorId",
                table: "SolicitudesPresupuestarias",
                column: "RechazadoPorId");

            migrationBuilder.AddForeignKey(
                name: "FK_SolicitudesPresupuestarias_Personas_RechazadoPorId",
                table: "SolicitudesPresupuestarias",
                column: "RechazadoPorId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SolicitudesPresupuestarias_Personas_RechazadoPorId",
                table: "SolicitudesPresupuestarias");

            migrationBuilder.DropIndex(
                name: "IX_SolicitudesPresupuestarias_RechazadoPorId",
                table: "SolicitudesPresupuestarias");

            migrationBuilder.DropColumn(
                name: "RechazadoFecha",
                table: "SolicitudesPresupuestarias");

            migrationBuilder.DropColumn(
                name: "RechazadoPorId",
                table: "SolicitudesPresupuestarias");
        }
    }
}
