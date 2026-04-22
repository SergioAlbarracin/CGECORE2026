using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig154 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EntidadesConcentradas",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ConcentradoraId = table.Column<int>(nullable: true),
                    ConcentradaId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntidadesConcentradas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EntidadesConcentradas_Entidades_ConcentradaId",
                        column: x => x.ConcentradaId,
                        principalTable: "Entidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EntidadesConcentradas_Entidades_ConcentradoraId",
                        column: x => x.ConcentradoraId,
                        principalTable: "Entidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EntidadesConcentradas_ConcentradaId",
                table: "EntidadesConcentradas",
                column: "ConcentradaId");

            migrationBuilder.CreateIndex(
                name: "IX_EntidadesConcentradas_ConcentradoraId",
                table: "EntidadesConcentradas",
                column: "ConcentradoraId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EntidadesConcentradas");
        }
    }
}
