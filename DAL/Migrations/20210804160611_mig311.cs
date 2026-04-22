using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig311 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ObservacionesRechazo",
                table: "RendicionViaticos",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "RechazadoPorId",
                table: "RendicionViaticos",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Rechazo",
                table: "RendicionViaticos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RendicionViaticos_RechazadoPorId",
                table: "RendicionViaticos",
                column: "RechazadoPorId");

            migrationBuilder.AddForeignKey(
                name: "FK_RendicionViaticos_Personas_RechazadoPorId",
                table: "RendicionViaticos",
                column: "RechazadoPorId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RendicionViaticos_Personas_RechazadoPorId",
                table: "RendicionViaticos");

            migrationBuilder.DropIndex(
                name: "IX_RendicionViaticos_RechazadoPorId",
                table: "RendicionViaticos");

            migrationBuilder.DropColumn(
                name: "ObservacionesRechazo",
                table: "RendicionViaticos");

            migrationBuilder.DropColumn(
                name: "RechazadoPorId",
                table: "RendicionViaticos");

            migrationBuilder.DropColumn(
                name: "Rechazo",
                table: "RendicionViaticos");
        }
    }
}
