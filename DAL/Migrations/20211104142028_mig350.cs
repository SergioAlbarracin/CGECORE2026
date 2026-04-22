using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig350 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaRechazo",
                table: "ElevacionCGEViaticos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObservacionesRechazo",
                table: "ElevacionCGEViaticos",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "PersonaRechazoId",
                table: "ElevacionCGEViaticos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ElevacionCGEViaticos_PersonaRechazoId",
                table: "ElevacionCGEViaticos",
                column: "PersonaRechazoId");

            migrationBuilder.AddForeignKey(
                name: "FK_ElevacionCGEViaticos_Personas_PersonaRechazoId",
                table: "ElevacionCGEViaticos",
                column: "PersonaRechazoId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ElevacionCGEViaticos_Personas_PersonaRechazoId",
                table: "ElevacionCGEViaticos");

            migrationBuilder.DropIndex(
                name: "IX_ElevacionCGEViaticos_PersonaRechazoId",
                table: "ElevacionCGEViaticos");

            migrationBuilder.DropColumn(
                name: "FechaRechazo",
                table: "ElevacionCGEViaticos");

            migrationBuilder.DropColumn(
                name: "ObservacionesRechazo",
                table: "ElevacionCGEViaticos");

            migrationBuilder.DropColumn(
                name: "PersonaRechazoId",
                table: "ElevacionCGEViaticos");
        }
    }
}
