using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig663 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ULH_Personas_EncPreId",
                table: "ULH");

            migrationBuilder.DropForeignKey(
                name: "FK_ULH_Personas_EncSAFId",
                table: "ULH");

            migrationBuilder.DropIndex(
                name: "IX_ULH_EncPreId",
                table: "ULH");

            migrationBuilder.DropIndex(
                name: "IX_ULH_EncSAFId",
                table: "ULH");

            migrationBuilder.DropColumn(
                name: "EncPreId",
                table: "ULH");

            migrationBuilder.DropColumn(
                name: "EncSAFId",
                table: "ULH");

            migrationBuilder.AddColumn<long>(
                name: "EncPreId",
                table: "SAF",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "EncSAFId",
                table: "SAF",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Whatsapp1",
                table: "SAF",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Whatsapp2",
                table: "SAF",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Whatsapp3",
                table: "SAF",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SAF_EncPreId",
                table: "SAF",
                column: "EncPreId");

            migrationBuilder.CreateIndex(
                name: "IX_SAF_EncSAFId",
                table: "SAF",
                column: "EncSAFId");

            migrationBuilder.AddForeignKey(
                name: "FK_SAF_Personas_EncPreId",
                table: "SAF",
                column: "EncPreId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SAF_Personas_EncSAFId",
                table: "SAF",
                column: "EncSAFId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SAF_Personas_EncPreId",
                table: "SAF");

            migrationBuilder.DropForeignKey(
                name: "FK_SAF_Personas_EncSAFId",
                table: "SAF");

            migrationBuilder.DropIndex(
                name: "IX_SAF_EncPreId",
                table: "SAF");

            migrationBuilder.DropIndex(
                name: "IX_SAF_EncSAFId",
                table: "SAF");

            migrationBuilder.DropColumn(
                name: "EncPreId",
                table: "SAF");

            migrationBuilder.DropColumn(
                name: "EncSAFId",
                table: "SAF");

            migrationBuilder.DropColumn(
                name: "Whatsapp1",
                table: "SAF");

            migrationBuilder.DropColumn(
                name: "Whatsapp2",
                table: "SAF");

            migrationBuilder.DropColumn(
                name: "Whatsapp3",
                table: "SAF");

            migrationBuilder.AddColumn<long>(
                name: "EncPreId",
                table: "ULH",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "EncSAFId",
                table: "ULH",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ULH_EncPreId",
                table: "ULH",
                column: "EncPreId");

            migrationBuilder.CreateIndex(
                name: "IX_ULH_EncSAFId",
                table: "ULH",
                column: "EncSAFId");

            migrationBuilder.AddForeignKey(
                name: "FK_ULH_Personas_EncPreId",
                table: "ULH",
                column: "EncPreId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ULH_Personas_EncSAFId",
                table: "ULH",
                column: "EncSAFId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
