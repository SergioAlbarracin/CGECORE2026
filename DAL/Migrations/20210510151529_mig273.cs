using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig273 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "AuxULHId",
                table: "ULH",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "EncULHId",
                table: "ULH",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "JefeSAFId",
                table: "ULH",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ULH_AuxULHId",
                table: "ULH",
                column: "AuxULHId");

            migrationBuilder.CreateIndex(
                name: "IX_ULH_EncULHId",
                table: "ULH",
                column: "EncULHId");

            migrationBuilder.CreateIndex(
                name: "IX_ULH_JefeSAFId",
                table: "ULH",
                column: "JefeSAFId");

            migrationBuilder.AddForeignKey(
                name: "FK_ULH_Personas_AuxULHId",
                table: "ULH",
                column: "AuxULHId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ULH_Personas_EncULHId",
                table: "ULH",
                column: "EncULHId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ULH_Personas_JefeSAFId",
                table: "ULH",
                column: "JefeSAFId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ULH_Personas_AuxULHId",
                table: "ULH");

            migrationBuilder.DropForeignKey(
                name: "FK_ULH_Personas_EncULHId",
                table: "ULH");

            migrationBuilder.DropForeignKey(
                name: "FK_ULH_Personas_JefeSAFId",
                table: "ULH");

            migrationBuilder.DropIndex(
                name: "IX_ULH_AuxULHId",
                table: "ULH");

            migrationBuilder.DropIndex(
                name: "IX_ULH_EncULHId",
                table: "ULH");

            migrationBuilder.DropIndex(
                name: "IX_ULH_JefeSAFId",
                table: "ULH");

            migrationBuilder.DropColumn(
                name: "AuxULHId",
                table: "ULH");

            migrationBuilder.DropColumn(
                name: "EncULHId",
                table: "ULH");

            migrationBuilder.DropColumn(
                name: "JefeSAFId",
                table: "ULH");
        }
    }
}
