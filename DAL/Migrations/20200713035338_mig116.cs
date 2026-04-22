using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig116 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EscalaId",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TipoId",
                table: "ConceptosHaberes",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LiquidacionesPersonas",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    LiquidacionId = table.Column<int>(nullable: true),
                    PersonaId = table.Column<long>(nullable: true),
                    UnidadId = table.Column<int>(nullable: true),
                    CategoriaId = table.Column<int>(nullable: true),
                    Antiguedad = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiquidacionesPersonas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LiquidacionesPersonas_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiquidacionesPersonas_LiquidacionesMensuales_LiquidacionId",
                        column: x => x.LiquidacionId,
                        principalTable: "LiquidacionesMensuales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiquidacionesPersonas_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiquidacionesPersonas_Unidades_UnidadId",
                        column: x => x.UnidadId,
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TiposConceptos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    Escala = table.Column<bool>(nullable: false),
                    Valor = table.Column<bool>(nullable: false),
                    SumaFija = table.Column<bool>(nullable: false),
                    PorcentajeEscala = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposConceptos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LiquidacionesRenglones",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    LiquidacionId = table.Column<int>(nullable: true),
                    PersonaId = table.Column<long>(nullable: true),
                    ConceptoId = table.Column<int>(nullable: true),
                    Importe = table.Column<decimal>(nullable: false),
                    Observaciones = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiquidacionesRenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LiquidacionesRenglones_ConceptosHaberes_ConceptoId",
                        column: x => x.ConceptoId,
                        principalTable: "ConceptosHaberes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiquidacionesRenglones_LiquidacionesMensuales_LiquidacionId",
                        column: x => x.LiquidacionId,
                        principalTable: "LiquidacionesMensuales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiquidacionesRenglones_LiquidacionesPersonas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "LiquidacionesPersonas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesMensuales_EscalaId",
                table: "LiquidacionesMensuales",
                column: "EscalaId");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_TipoId",
                table: "ConceptosHaberes",
                column: "TipoId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesPersonas_CategoriaId",
                table: "LiquidacionesPersonas",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesPersonas_LiquidacionId",
                table: "LiquidacionesPersonas",
                column: "LiquidacionId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesPersonas_PersonaId",
                table: "LiquidacionesPersonas",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesPersonas_UnidadId",
                table: "LiquidacionesPersonas",
                column: "UnidadId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesRenglones_ConceptoId",
                table: "LiquidacionesRenglones",
                column: "ConceptoId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesRenglones_LiquidacionId",
                table: "LiquidacionesRenglones",
                column: "LiquidacionId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesRenglones_PersonaId",
                table: "LiquidacionesRenglones",
                column: "PersonaId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConceptosHaberes_TiposConceptos_TipoId",
                table: "ConceptosHaberes",
                column: "TipoId",
                principalTable: "TiposConceptos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesMensuales_EscalasCabecera_EscalaId",
                table: "LiquidacionesMensuales",
                column: "EscalaId",
                principalTable: "EscalasCabecera",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConceptosHaberes_TiposConceptos_TipoId",
                table: "ConceptosHaberes");

            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesMensuales_EscalasCabecera_EscalaId",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropTable(
                name: "LiquidacionesRenglones");

            migrationBuilder.DropTable(
                name: "TiposConceptos");

            migrationBuilder.DropTable(
                name: "LiquidacionesPersonas");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesMensuales_EscalaId",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_TipoId",
                table: "ConceptosHaberes");

            migrationBuilder.DropColumn(
                name: "EscalaId",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "TipoId",
                table: "ConceptosHaberes");
        }
    }
}
