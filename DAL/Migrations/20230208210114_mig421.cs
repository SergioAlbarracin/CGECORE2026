using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig421 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TiempoMinimoGradoMaximo",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CategoriaId = table.Column<int>(nullable: true),
                    ArmaId = table.Column<int>(nullable: true),
                    MesesTiempoMinimo = table.Column<int>(nullable: false),
                    GradoMaximo = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiempoMinimoGradoMaximo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TiempoMinimoGradoMaximo_ArmasEspecialidades_ArmaId",
                        column: x => x.ArmaId,
                        principalTable: "ArmasEspecialidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TiempoMinimoGradoMaximo_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TiempoMinimoGradoMaximo_ArmaId",
                table: "TiempoMinimoGradoMaximo",
                column: "ArmaId");

            migrationBuilder.CreateIndex(
                name: "IX_TiempoMinimoGradoMaximo_CategoriaId",
                table: "TiempoMinimoGradoMaximo",
                column: "CategoriaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TiempoMinimoGradoMaximo");
        }
    }
}
