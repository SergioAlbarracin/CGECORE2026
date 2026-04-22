using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig346 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CancelablePersona",
                table: "ConceptosHaberes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Mail",
                table: "ConceptosHaberes",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PersonasConceptosCancelados",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    PersonaId = table.Column<long>(nullable: true),
                    ConceptoId = table.Column<int>(nullable: true),
                    Observaciones = table.Column<string>(nullable: true),
                    AnulaCancelacion = table.Column<DateTime>(nullable: true),
                    FechaCancelacion = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonasConceptosCancelados", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonasConceptosCancelados_ConceptosHaberes_ConceptoId",
                        column: x => x.ConceptoId,
                        principalTable: "ConceptosHaberes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasConceptosCancelados_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonasConceptosCancelados_ConceptoId",
                table: "PersonasConceptosCancelados",
                column: "ConceptoId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasConceptosCancelados_PersonaId",
                table: "PersonasConceptosCancelados",
                column: "PersonaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PersonasConceptosCancelados");

            migrationBuilder.DropColumn(
                name: "CancelablePersona",
                table: "ConceptosHaberes");

            migrationBuilder.DropColumn(
                name: "Mail",
                table: "ConceptosHaberes");
        }
    }
}
