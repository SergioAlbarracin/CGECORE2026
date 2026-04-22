using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig338 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AnoOP",
                table: "ElevacionCGEViaticos",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ConfeccionOP",
                table: "ElevacionCGEViaticos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EnvioBNAId",
                table: "ElevacionCGEViaticos",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EnvioEquipoBanco",
                table: "ElevacionCGEViaticos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumeroOP",
                table: "ElevacionCGEViaticos",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ElevacionCGEViaticos_EnvioBNAId",
                table: "ElevacionCGEViaticos",
                column: "EnvioBNAId");

            migrationBuilder.AddForeignKey(
                name: "FK_ElevacionCGEViaticos_EnviosBNA_EnvioBNAId",
                table: "ElevacionCGEViaticos",
                column: "EnvioBNAId",
                principalTable: "EnviosBNA",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ElevacionCGEViaticos_EnviosBNA_EnvioBNAId",
                table: "ElevacionCGEViaticos");

            migrationBuilder.DropIndex(
                name: "IX_ElevacionCGEViaticos_EnvioBNAId",
                table: "ElevacionCGEViaticos");

            migrationBuilder.DropColumn(
                name: "AnoOP",
                table: "ElevacionCGEViaticos");

            migrationBuilder.DropColumn(
                name: "ConfeccionOP",
                table: "ElevacionCGEViaticos");

            migrationBuilder.DropColumn(
                name: "EnvioBNAId",
                table: "ElevacionCGEViaticos");

            migrationBuilder.DropColumn(
                name: "EnvioEquipoBanco",
                table: "ElevacionCGEViaticos");

            migrationBuilder.DropColumn(
                name: "NumeroOP",
                table: "ElevacionCGEViaticos");
        }
    }
}
