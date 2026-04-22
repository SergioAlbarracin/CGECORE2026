using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig234 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EscalasConceptos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CabeceraId = table.Column<int>(nullable: true),
                    CategoriaId = table.Column<int>(nullable: true),
                    ConceptoId = table.Column<int>(nullable: true),
                    Importe = table.Column<decimal>(nullable: false),
                    Porcentaje = table.Column<decimal>(nullable: false),
                    ImporteHoras = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EscalasConceptos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EscalasConceptos_EscalasCabecera_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "EscalasCabecera",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EscalasConceptos_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EscalasConceptos_ConceptosHaberes_ConceptoId",
                        column: x => x.ConceptoId,
                        principalTable: "ConceptosHaberes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EscalasConceptos_CabeceraId",
                table: "EscalasConceptos",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_EscalasConceptos_CategoriaId",
                table: "EscalasConceptos",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_EscalasConceptos_ConceptoId",
                table: "EscalasConceptos",
                column: "ConceptoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EscalasConceptos");
        }
    }
}
