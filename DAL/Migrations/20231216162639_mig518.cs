using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig518 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ComparaRenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    PersonaId = table.Column<long>(nullable: true),
                    ConceptoOrigenId = table.Column<int>(nullable: true),
                    ConceptoDestinoId = table.Column<int>(nullable: true),
                    Importe = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComparaRenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ComparaRenglones_ConceptosHaberes_ConceptoDestinoId",
                        column: x => x.ConceptoDestinoId,
                        principalTable: "ConceptosHaberes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ComparaRenglones_ConceptosHaberes_ConceptoOrigenId",
                        column: x => x.ConceptoOrigenId,
                        principalTable: "ConceptosHaberes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ComparaRenglones_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ComparaRenglones_ConceptoDestinoId",
                table: "ComparaRenglones",
                column: "ConceptoDestinoId");

            migrationBuilder.CreateIndex(
                name: "IX_ComparaRenglones_ConceptoOrigenId",
                table: "ComparaRenglones",
                column: "ConceptoOrigenId");

            migrationBuilder.CreateIndex(
                name: "IX_ComparaRenglones_PersonaId",
                table: "ComparaRenglones",
                column: "PersonaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ComparaRenglones");
        }
    }
}
