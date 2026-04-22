using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig825 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EscalasDGSCabecera",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Desde = table.Column<DateTime>(nullable: false),
                    Hasta = table.Column<DateTime>(nullable: false),
                    Observaciones = table.Column<string>(nullable: true),
                    FechaBaja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EscalasDGSCabecera", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EscalasDGSRenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CabeceraId = table.Column<int>(nullable: true),
                    UnidadId = table.Column<int>(nullable: true),
                    Menor = table.Column<decimal>(nullable: false),
                    Mayor = table.Column<decimal>(nullable: false),
                    ConAsistencia = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EscalasDGSRenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EscalasDGSRenglones_EscalasDGSCabecera_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "EscalasDGSCabecera",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EscalasDGSRenglones_Unidades_UnidadId",
                        column: x => x.UnidadId,
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EscalasDGSRenglones_CabeceraId",
                table: "EscalasDGSRenglones",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_EscalasDGSRenglones_UnidadId",
                table: "EscalasDGSRenglones",
                column: "UnidadId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EscalasDGSRenglones");

            migrationBuilder.DropTable(
                name: "EscalasDGSCabecera");
        }
    }
}
