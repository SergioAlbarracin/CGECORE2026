using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig244 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EntidadesTiposDescuentos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    EntidadId = table.Column<int>(nullable: true),
                    TipoId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntidadesTiposDescuentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EntidadesTiposDescuentos_Entidades_EntidadId",
                        column: x => x.EntidadId,
                        principalTable: "Entidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EntidadesTiposDescuentos_TiposDescuentos_TipoId",
                        column: x => x.TipoId,
                        principalTable: "TiposDescuentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EntidadesTiposDescuentos_EntidadId",
                table: "EntidadesTiposDescuentos",
                column: "EntidadId");

            migrationBuilder.CreateIndex(
                name: "IX_EntidadesTiposDescuentos_TipoId",
                table: "EntidadesTiposDescuentos",
                column: "TipoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EntidadesTiposDescuentos");
        }
    }
}
