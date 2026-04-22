using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig110 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConceptosHaberes",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Abreviatura = table.Column<string>(nullable: true),
                    Nombre = table.Column<string>(nullable: true),
                    Codigo = table.Column<int>(nullable: false),
                    SubCodigo = table.Column<string>(nullable: true),
                    Signo = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConceptosHaberes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PersonasConceptos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    PersonaId = table.Column<long>(nullable: true),
                    ConceptosId = table.Column<int>(nullable: true),
                    Desde = table.Column<DateTime>(nullable: false),
                    Hasta = table.Column<DateTime>(nullable: false),
                    Valor = table.Column<decimal>(nullable: false),
                    Observaciones = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonasConceptos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonasConceptos_ConceptosHaberes_ConceptosId",
                        column: x => x.ConceptosId,
                        principalTable: "ConceptosHaberes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasConceptos_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonasConceptos_ConceptosId",
                table: "PersonasConceptos",
                column: "ConceptosId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasConceptos_PersonaId",
                table: "PersonasConceptos",
                column: "PersonaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PersonasConceptos");

            migrationBuilder.DropTable(
                name: "ConceptosHaberes");
        }
    }
}
