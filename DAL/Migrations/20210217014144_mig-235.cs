using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig235 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EscalasSeguros",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CabeceraId = table.Column<int>(nullable: true),
                    CategoriaId = table.Column<int>(nullable: true),
                    ConceptoId = table.Column<int>(nullable: true),
                    EdadDesde = table.Column<int>(nullable: false),
                    EdadHasta = table.Column<int>(nullable: false),
                    Importe = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EscalasSeguros", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EscalasSeguros_EscalasCabecera_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "EscalasCabecera",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EscalasSeguros_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EscalasSeguros_ConceptosHaberes_ConceptoId",
                        column: x => x.ConceptoId,
                        principalTable: "ConceptosHaberes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EscalasSeguros_CabeceraId",
                table: "EscalasSeguros",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_EscalasSeguros_CategoriaId",
                table: "EscalasSeguros",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_EscalasSeguros_ConceptoId",
                table: "EscalasSeguros",
                column: "ConceptoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EscalasSeguros");
        }
    }
}
