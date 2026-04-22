using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig352 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "BajaReal",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TipoBajaId",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TiposBajas",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposBajas", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Personas_TipoBajaId",
                table: "Personas",
                column: "TipoBajaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_TiposBajas_TipoBajaId",
                table: "Personas",
                column: "TipoBajaId",
                principalTable: "TiposBajas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_TiposBajas_TipoBajaId",
                table: "Personas");

            migrationBuilder.DropTable(
                name: "TiposBajas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_TipoBajaId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "BajaReal",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "TipoBajaId",
                table: "Personas");
        }
    }
}
