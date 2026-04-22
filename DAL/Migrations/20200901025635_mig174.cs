using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig174 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DocumentosDependientes",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CabeceraId = table.Column<int>(nullable: true),
                    DocumentoDependienteId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentosDependientes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentosDependientes_Documentos_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "Documentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentosDependientes_Documentos_DocumentoDependienteId",
                        column: x => x.DocumentoDependienteId,
                        principalTable: "Documentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosDependientes_CabeceraId",
                table: "DocumentosDependientes",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosDependientes_DocumentoDependienteId",
                table: "DocumentosDependientes",
                column: "DocumentoDependienteId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DocumentosDependientes");
        }
    }
}
