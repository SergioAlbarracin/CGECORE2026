using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig399 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConceptosExcluyentes",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConceptosExcluyentes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConceptosExcluyentesRenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ConceptoId = table.Column<int>(nullable: true),
                    CabeceraId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConceptosExcluyentesRenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConceptosExcluyentesRenglones_ConceptosExcluyentes_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "ConceptosExcluyentes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConceptosExcluyentesRenglones_ConceptosHaberes_ConceptoId",
                        column: x => x.ConceptoId,
                        principalTable: "ConceptosHaberes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosExcluyentesRenglones_CabeceraId",
                table: "ConceptosExcluyentesRenglones",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosExcluyentesRenglones_ConceptoId",
                table: "ConceptosExcluyentesRenglones",
                column: "ConceptoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConceptosExcluyentesRenglones");

            migrationBuilder.DropTable(
                name: "ConceptosExcluyentes");
        }
    }
}
