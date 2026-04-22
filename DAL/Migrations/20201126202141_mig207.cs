using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig207 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Anexo10DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo11DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo12DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo13DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo14DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo1DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo2DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo3DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo4DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo5DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo6DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo7DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo8DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "Anexo9DGAF",
                table: "LiquidacionesMensuales");

            migrationBuilder.CreateTable(
                name: "AnexosDGAF",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnexosDGAF", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LiquidacionesAnexosDGAF",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    LiquidacionId = table.Column<int>(nullable: true),
                    AnexoId = table.Column<int>(nullable: true),
                    Binario = table.Column<byte[]>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiquidacionesAnexosDGAF", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LiquidacionesAnexosDGAF_AnexosDGAF_AnexoId",
                        column: x => x.AnexoId,
                        principalTable: "AnexosDGAF",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiquidacionesAnexosDGAF_LiquidacionesMensuales_LiquidacionId",
                        column: x => x.LiquidacionId,
                        principalTable: "LiquidacionesMensuales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesAnexosDGAF_AnexoId",
                table: "LiquidacionesAnexosDGAF",
                column: "AnexoId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesAnexosDGAF_LiquidacionId",
                table: "LiquidacionesAnexosDGAF",
                column: "LiquidacionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LiquidacionesAnexosDGAF");

            migrationBuilder.DropTable(
                name: "AnexosDGAF");

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo10DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo11DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo12DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo13DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo14DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo1DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo2DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo3DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo4DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo5DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo6DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo7DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo8DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Anexo9DGAF",
                table: "LiquidacionesMensuales",
                nullable: true);
        }
    }
}
