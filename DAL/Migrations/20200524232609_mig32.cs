using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig32 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FirmantesFrecuentes",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    UsuarioId = table.Column<long>(nullable: true),
                    FirmanteId = table.Column<long>(nullable: true),
                    Cargo = table.Column<string>(nullable: true),
                    Baja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FirmantesFrecuentes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FirmantesFrecuentes_Personas_FirmanteId",
                        column: x => x.FirmanteId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FirmantesFrecuentes_Personas_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FirmantesFrecuentes_FirmanteId",
                table: "FirmantesFrecuentes",
                column: "FirmanteId");

            migrationBuilder.CreateIndex(
                name: "IX_FirmantesFrecuentes_UsuarioId",
                table: "FirmantesFrecuentes",
                column: "UsuarioId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FirmantesFrecuentes");
        }
    }
}
