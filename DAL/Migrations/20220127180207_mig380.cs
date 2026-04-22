using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig380 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "SolicitudesPresupuestarias",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "UsuarioBajaId",
                table: "SolicitudesPresupuestarias",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesPresupuestarias_UsuarioBajaId",
                table: "SolicitudesPresupuestarias",
                column: "UsuarioBajaId");

            migrationBuilder.AddForeignKey(
                name: "FK_SolicitudesPresupuestarias_Personas_UsuarioBajaId",
                table: "SolicitudesPresupuestarias",
                column: "UsuarioBajaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SolicitudesPresupuestarias_Personas_UsuarioBajaId",
                table: "SolicitudesPresupuestarias");

            migrationBuilder.DropIndex(
                name: "IX_SolicitudesPresupuestarias_UsuarioBajaId",
                table: "SolicitudesPresupuestarias");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "SolicitudesPresupuestarias");

            migrationBuilder.DropColumn(
                name: "UsuarioBajaId",
                table: "SolicitudesPresupuestarias");
        }
    }
}
