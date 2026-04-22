using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig287 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TiposSeguros",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposSeguros", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PersonasSeguros",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    PersonaId = table.Column<long>(nullable: true),
                    TipoSeguroId = table.Column<int>(nullable: true),
                    Alta = table.Column<DateTime>(nullable: true),
                    Baja = table.Column<DateTime>(nullable: true),
                    ConfirmadoPersonaId = table.Column<long>(nullable: true),
                    Confirmado = table.Column<DateTime>(nullable: true),
                    Observaciones = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonasSeguros", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonasSeguros_Personas_ConfirmadoPersonaId",
                        column: x => x.ConfirmadoPersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasSeguros_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasSeguros_TiposSeguros_TipoSeguroId",
                        column: x => x.TipoSeguroId,
                        principalTable: "TiposSeguros",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonasSeguros_ConfirmadoPersonaId",
                table: "PersonasSeguros",
                column: "ConfirmadoPersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasSeguros_PersonaId",
                table: "PersonasSeguros",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasSeguros_TipoSeguroId",
                table: "PersonasSeguros",
                column: "TipoSeguroId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PersonasSeguros");

            migrationBuilder.DropTable(
                name: "TiposSeguros");
        }
    }
}
