using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig148 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PresentacionesGanancias",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Ejercicio = table.Column<int>(nullable: false),
                    NumeroPresentacion = table.Column<int>(nullable: false),
                    FechaPresentacion = table.Column<DateTime>(nullable: false),
                    FechaSubida = table.Column<DateTime>(nullable: false),
                    PersonaId = table.Column<long>(nullable: true),
                    PDF = table.Column<byte[]>(nullable: true),
                    AgenteRetencionCUIT = table.Column<string>(nullable: true),
                    AgenteRetencionDenominacion = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PresentacionesGanancias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PresentacionesGanancias_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PresentacionesGanancias_PersonaId",
                table: "PresentacionesGanancias",
                column: "PersonaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PresentacionesGanancias");
        }
    }
}
