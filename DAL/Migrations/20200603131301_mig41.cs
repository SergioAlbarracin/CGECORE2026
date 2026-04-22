using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig41 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaHoraActualizacion",
                table: "Personas",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "PerfilId",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UsuarioActualizadorId",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personas_PerfilId",
                table: "Personas",
                column: "PerfilId");

            migrationBuilder.CreateIndex(
                name: "IX_Personas_UsuarioActualizadorId",
                table: "Personas",
                column: "UsuarioActualizadorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_Perfiles_PerfilId",
                table: "Personas",
                column: "PerfilId",
                principalTable: "Perfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_Personas_UsuarioActualizadorId",
                table: "Personas",
                column: "UsuarioActualizadorId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_Perfiles_PerfilId",
                table: "Personas");

            migrationBuilder.DropForeignKey(
                name: "FK_Personas_Personas_UsuarioActualizadorId",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_PerfilId",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_UsuarioActualizadorId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "FechaHoraActualizacion",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "PerfilId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "UsuarioActualizadorId",
                table: "Personas");
        }
    }
}
