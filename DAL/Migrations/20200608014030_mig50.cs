using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig50 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ConceptoDescuentoId",
                table: "DescuentosMensualesRenglones",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ConceptosDescuentos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Codigo = table.Column<int>(nullable: false),
                    SubCodigo = table.Column<string>(nullable: true),
                    Nombre = table.Column<string>(nullable: true),
                    EntidadId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConceptosDescuentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConceptosDescuentos_Entidades_EntidadId",
                        column: x => x.EntidadId,
                        principalTable: "Entidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DescuentosMensualesRenglones_ConceptoDescuentoId",
                table: "DescuentosMensualesRenglones",
                column: "ConceptoDescuentoId");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosDescuentos_EntidadId",
                table: "ConceptosDescuentos",
                column: "EntidadId");

            migrationBuilder.AddForeignKey(
                name: "FK_DescuentosMensualesRenglones_ConceptosDescuentos_ConceptoDescuentoId",
                table: "DescuentosMensualesRenglones",
                column: "ConceptoDescuentoId",
                principalTable: "ConceptosDescuentos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DescuentosMensualesRenglones_ConceptosDescuentos_ConceptoDescuentoId",
                table: "DescuentosMensualesRenglones");

            migrationBuilder.DropTable(
                name: "ConceptosDescuentos");

            migrationBuilder.DropIndex(
                name: "IX_DescuentosMensualesRenglones_ConceptoDescuentoId",
                table: "DescuentosMensualesRenglones");

            migrationBuilder.DropColumn(
                name: "ConceptoDescuentoId",
                table: "DescuentosMensualesRenglones");
        }
    }
}
