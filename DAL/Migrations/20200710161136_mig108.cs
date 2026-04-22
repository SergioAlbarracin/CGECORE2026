using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig108 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CircuitoId",
                table: "ViaticosCabecera",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CircuitosControlViaticos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Programa = table.Column<int>(nullable: false),
                    UnidadId = table.Column<int>(nullable: true),
                    ContralorId = table.Column<int>(nullable: true),
                    PagadorId = table.Column<int>(nullable: true),
                    Descripcion = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CircuitosControlViaticos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CircuitosControlViaticos_Unidades_ContralorId",
                        column: x => x.ContralorId,
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CircuitosControlViaticos_SAF_PagadorId",
                        column: x => x.PagadorId,
                        principalTable: "SAF",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CircuitosControlViaticos_Unidades_UnidadId",
                        column: x => x.UnidadId,
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ViaticosCabecera_CircuitoId",
                table: "ViaticosCabecera",
                column: "CircuitoId");

            migrationBuilder.CreateIndex(
                name: "IX_Personas_NOU",
                table: "Personas",
                column: "NOU");

            migrationBuilder.CreateIndex(
                name: "IX_CircuitosControlViaticos_ContralorId",
                table: "CircuitosControlViaticos",
                column: "ContralorId");

            migrationBuilder.CreateIndex(
                name: "IX_CircuitosControlViaticos_PagadorId",
                table: "CircuitosControlViaticos",
                column: "PagadorId");

            migrationBuilder.CreateIndex(
                name: "IX_CircuitosControlViaticos_UnidadId",
                table: "CircuitosControlViaticos",
                column: "UnidadId");

            migrationBuilder.AddForeignKey(
                name: "FK_ViaticosCabecera_CircuitosControlViaticos_CircuitoId",
                table: "ViaticosCabecera",
                column: "CircuitoId",
                principalTable: "CircuitosControlViaticos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ViaticosCabecera_CircuitosControlViaticos_CircuitoId",
                table: "ViaticosCabecera");

            migrationBuilder.DropTable(
                name: "CircuitosControlViaticos");

            migrationBuilder.DropIndex(
                name: "IX_ViaticosCabecera_CircuitoId",
                table: "ViaticosCabecera");

            migrationBuilder.DropIndex(
                name: "IX_Personas_NOU",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "CircuitoId",
                table: "ViaticosCabecera");
        }
    }
}
