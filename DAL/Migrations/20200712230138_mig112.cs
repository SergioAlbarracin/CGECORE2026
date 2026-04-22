using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig112 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaHoraActualizacion",
                table: "PersonasConceptos",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "UsuarioActualizadorId",
                table: "PersonasConceptos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonasConceptos_UsuarioActualizadorId",
                table: "PersonasConceptos",
                column: "UsuarioActualizadorId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasConceptos_Personas_UsuarioActualizadorId",
                table: "PersonasConceptos",
                column: "UsuarioActualizadorId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasConceptos_Personas_UsuarioActualizadorId",
                table: "PersonasConceptos");

            migrationBuilder.DropIndex(
                name: "IX_PersonasConceptos_UsuarioActualizadorId",
                table: "PersonasConceptos");

            migrationBuilder.DropColumn(
                name: "FechaHoraActualizacion",
                table: "PersonasConceptos");

            migrationBuilder.DropColumn(
                name: "UsuarioActualizadorId",
                table: "PersonasConceptos");
        }
    }
}
