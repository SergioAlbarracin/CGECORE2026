using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig107 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ElevacionId",
                table: "RendicionViaticos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SAFId",
                table: "RendicionViaticos",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ElevacionCGEViaticos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Binario = table.Column<byte[]>(nullable: true),
                    QR = table.Column<byte[]>(nullable: true),
                    Token = table.Column<string>(nullable: true),
                    Descripcion = table.Column<string>(nullable: true),
                    Fecha = table.Column<DateTime>(nullable: false),
                    ElevacionCGE = table.Column<DateTime>(nullable: true),
                    ProcesadaCGE = table.Column<DateTime>(nullable: true),
                    SAFId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ElevacionCGEViaticos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ElevacionCGEViaticos_SAF_SAFId",
                        column: x => x.SAFId,
                        principalTable: "SAF",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RendicionViaticos_ElevacionId",
                table: "RendicionViaticos",
                column: "ElevacionId");

            migrationBuilder.CreateIndex(
                name: "IX_RendicionViaticos_SAFId",
                table: "RendicionViaticos",
                column: "SAFId");

            migrationBuilder.CreateIndex(
                name: "IX_ElevacionCGEViaticos_SAFId",
                table: "ElevacionCGEViaticos",
                column: "SAFId");

            migrationBuilder.AddForeignKey(
                name: "FK_RendicionViaticos_ElevacionCGEViaticos_ElevacionId",
                table: "RendicionViaticos",
                column: "ElevacionId",
                principalTable: "ElevacionCGEViaticos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RendicionViaticos_SAF_SAFId",
                table: "RendicionViaticos",
                column: "SAFId",
                principalTable: "SAF",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RendicionViaticos_ElevacionCGEViaticos_ElevacionId",
                table: "RendicionViaticos");

            migrationBuilder.DropForeignKey(
                name: "FK_RendicionViaticos_SAF_SAFId",
                table: "RendicionViaticos");

            migrationBuilder.DropTable(
                name: "ElevacionCGEViaticos");

            migrationBuilder.DropIndex(
                name: "IX_RendicionViaticos_ElevacionId",
                table: "RendicionViaticos");

            migrationBuilder.DropIndex(
                name: "IX_RendicionViaticos_SAFId",
                table: "RendicionViaticos");

            migrationBuilder.DropColumn(
                name: "ElevacionId",
                table: "RendicionViaticos");

            migrationBuilder.DropColumn(
                name: "SAFId",
                table: "RendicionViaticos");
        }
    }
}
