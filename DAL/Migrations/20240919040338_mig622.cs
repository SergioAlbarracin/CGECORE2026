using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig622 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipoPaisId",
                table: "PersonasExterior",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TipoPais",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoPais", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PorcentajesCalde",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CategoriaId = table.Column<int>(nullable: true),
                    TipoPaisId = table.Column<int>(nullable: true),
                    Porcentaje = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PorcentajesCalde", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PorcentajesCalde_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PorcentajesCalde_TipoPais_TipoPaisId",
                        column: x => x.TipoPaisId,
                        principalTable: "TipoPais",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonasExterior_TipoPaisId",
                table: "PersonasExterior",
                column: "TipoPaisId");

            migrationBuilder.CreateIndex(
                name: "IX_PorcentajesCalde_CategoriaId",
                table: "PorcentajesCalde",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_PorcentajesCalde_TipoPaisId",
                table: "PorcentajesCalde",
                column: "TipoPaisId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasExterior_TipoPais_TipoPaisId",
                table: "PersonasExterior",
                column: "TipoPaisId",
                principalTable: "TipoPais",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasExterior_TipoPais_TipoPaisId",
                table: "PersonasExterior");

            migrationBuilder.DropTable(
                name: "PorcentajesCalde");

            migrationBuilder.DropTable(
                name: "TipoPais");

            migrationBuilder.DropIndex(
                name: "IX_PersonasExterior_TipoPaisId",
                table: "PersonasExterior");

            migrationBuilder.DropColumn(
                name: "TipoPaisId",
                table: "PersonasExterior");
        }
    }
}
