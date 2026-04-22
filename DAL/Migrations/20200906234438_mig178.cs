using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig178 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "Efectos",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "TipoEfectoId",
                table: "Efectos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Efectos_TipoEfectoId",
                table: "Efectos",
                column: "TipoEfectoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Efectos_TiposEfectos_TipoEfectoId",
                table: "Efectos",
                column: "TipoEfectoId",
                principalTable: "TiposEfectos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Efectos_TiposEfectos_TipoEfectoId",
                table: "Efectos");

            migrationBuilder.DropIndex(
                name: "IX_Efectos_TipoEfectoId",
                table: "Efectos");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "Efectos");

            migrationBuilder.DropColumn(
                name: "TipoEfectoId",
                table: "Efectos");
        }
    }
}
