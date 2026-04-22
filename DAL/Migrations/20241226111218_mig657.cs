using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig657 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "EnviadoPorId",
                table: "SolicitudesPresupuestarias",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaHoraEnviadoCGE",
                table: "SolicitudesPresupuestarias",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesPresupuestarias_EnviadoPorId",
                table: "SolicitudesPresupuestarias",
                column: "EnviadoPorId");

            migrationBuilder.AddForeignKey(
                name: "FK_SolicitudesPresupuestarias_Personas_EnviadoPorId",
                table: "SolicitudesPresupuestarias",
                column: "EnviadoPorId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SolicitudesPresupuestarias_Personas_EnviadoPorId",
                table: "SolicitudesPresupuestarias");

            migrationBuilder.DropIndex(
                name: "IX_SolicitudesPresupuestarias_EnviadoPorId",
                table: "SolicitudesPresupuestarias");

            migrationBuilder.DropColumn(
                name: "EnviadoPorId",
                table: "SolicitudesPresupuestarias");

            migrationBuilder.DropColumn(
                name: "FechaHoraEnviadoCGE",
                table: "SolicitudesPresupuestarias");
        }
    }
}
