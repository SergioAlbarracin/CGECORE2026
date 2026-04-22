using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig339 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PersonasCuentasHistorial",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    PersonaId = table.Column<long>(nullable: true),
                    FechaHora = table.Column<DateTime>(nullable: true),
                    CBU = table.Column<string>(nullable: true),
                    NumeroCuenta = table.Column<string>(nullable: true),
                    TarjetaDebito = table.Column<string>(nullable: true),
                    Observaciones = table.Column<string>(nullable: true),
                    ActualizadorId = table.Column<long>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonasCuentasHistorial", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonasCuentasHistorial_Personas_ActualizadorId",
                        column: x => x.ActualizadorId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasCuentasHistorial_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonasCuentasHistorial_ActualizadorId",
                table: "PersonasCuentasHistorial",
                column: "ActualizadorId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasCuentasHistorial_PersonaId",
                table: "PersonasCuentasHistorial",
                column: "PersonaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PersonasCuentasHistorial");
        }
    }
}
