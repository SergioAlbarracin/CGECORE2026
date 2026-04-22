using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig409 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "EnviadoCGE",
                table: "DocumentosGlobales",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UsuarioEnvioCGEId",
                table: "DocumentosGlobales",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosGlobales_UsuarioEnvioCGEId",
                table: "DocumentosGlobales",
                column: "UsuarioEnvioCGEId");

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentosGlobales_Personas_UsuarioEnvioCGEId",
                table: "DocumentosGlobales",
                column: "UsuarioEnvioCGEId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DocumentosGlobales_Personas_UsuarioEnvioCGEId",
                table: "DocumentosGlobales");

            migrationBuilder.DropIndex(
                name: "IX_DocumentosGlobales_UsuarioEnvioCGEId",
                table: "DocumentosGlobales");

            migrationBuilder.DropColumn(
                name: "EnviadoCGE",
                table: "DocumentosGlobales");

            migrationBuilder.DropColumn(
                name: "UsuarioEnvioCGEId",
                table: "DocumentosGlobales");
        }
    }
}
