using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig816 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TiposDocumentosValidacion",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposDocumentosValidacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ArchivosTiposDocumentosValidacion",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TipoId = table.Column<int>(nullable: true),
                    NombreArchivo = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArchivosTiposDocumentosValidacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArchivosTiposDocumentosValidacion_TiposDocumentosValidacion_TipoId",
                        column: x => x.TipoId,
                        principalTable: "TiposDocumentosValidacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ArchivosTiposDocumentosValidacion_TipoId",
                table: "ArchivosTiposDocumentosValidacion",
                column: "TipoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArchivosTiposDocumentosValidacion");

            migrationBuilder.DropTable(
                name: "TiposDocumentosValidacion");
        }
    }
}
