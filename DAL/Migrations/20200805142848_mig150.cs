using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig150 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LiquidacionesULH",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ULHId = table.Column<int>(nullable: true),
                    LiquidacionId = table.Column<int>(nullable: true),
                    Certificado = table.Column<DateTime>(nullable: false),
                    CertificanteId = table.Column<long>(nullable: true),
                    Binario = table.Column<byte[]>(nullable: true),
                    QR = table.Column<byte[]>(nullable: true),
                    Token = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiquidacionesULH", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LiquidacionesULH_Personas_CertificanteId",
                        column: x => x.CertificanteId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiquidacionesULH_LiquidacionesMensuales_LiquidacionId",
                        column: x => x.LiquidacionId,
                        principalTable: "LiquidacionesMensuales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiquidacionesULH_ULH_ULHId",
                        column: x => x.ULHId,
                        principalTable: "ULH",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesULH_CertificanteId",
                table: "LiquidacionesULH",
                column: "CertificanteId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesULH_LiquidacionId",
                table: "LiquidacionesULH",
                column: "LiquidacionId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesULH_ULHId",
                table: "LiquidacionesULH",
                column: "ULHId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LiquidacionesULH");
        }
    }
}
