using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig212 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "FirmaJefeSAF",
                table: "SAF",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "JefeSAFId",
                table: "SAF",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SAF_JefeSAFId",
                table: "SAF",
                column: "JefeSAFId");

            migrationBuilder.AddForeignKey(
                name: "FK_SAF_Personas_JefeSAFId",
                table: "SAF",
                column: "JefeSAFId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SAF_Personas_JefeSAFId",
                table: "SAF");

            migrationBuilder.DropIndex(
                name: "IX_SAF_JefeSAFId",
                table: "SAF");

            migrationBuilder.DropColumn(
                name: "FirmaJefeSAF",
                table: "SAF");

            migrationBuilder.DropColumn(
                name: "JefeSAFId",
                table: "SAF");
        }
    }
}
