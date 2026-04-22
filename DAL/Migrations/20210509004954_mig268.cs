using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig268 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PersonasCuentasBancarias",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    PersonaId = table.Column<long>(nullable: true),
                    SucursalId = table.Column<int>(nullable: true),
                    Solicitada = table.Column<DateTime>(nullable: true),
                    Observaciones = table.Column<string>(nullable: true),
                    AutorizadaULHId = table.Column<long>(nullable: true),
                    ObservacionesULH = table.Column<string>(nullable: true),
                    FechaULH = table.Column<DateTime>(nullable: true),
                    EjecutadaCGEId = table.Column<long>(nullable: true),
                    ObservacionesCGE = table.Column<string>(nullable: true),
                    FechaCGE = table.Column<DateTime>(nullable: true),
                    EnvioBNAId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonasCuentasBancarias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonasCuentasBancarias_Personas_AutorizadaULHId",
                        column: x => x.AutorizadaULHId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasCuentasBancarias_Personas_EjecutadaCGEId",
                        column: x => x.EjecutadaCGEId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasCuentasBancarias_EnviosBNA_EnvioBNAId",
                        column: x => x.EnvioBNAId,
                        principalTable: "EnviosBNA",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasCuentasBancarias_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasCuentasBancarias_SucursalesBNA_SucursalId",
                        column: x => x.SucursalId,
                        principalTable: "SucursalesBNA",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_CargoGanancias",
                table: "ConceptosHaberes",
                column: "CargoGanancias");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_RemunerativoGanancias",
                table: "ConceptosHaberes",
                column: "RemunerativoGanancias");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_SACAFIP",
                table: "ConceptosHaberes",
                column: "SACAFIP");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasCuentasBancarias_AutorizadaULHId",
                table: "PersonasCuentasBancarias",
                column: "AutorizadaULHId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasCuentasBancarias_EjecutadaCGEId",
                table: "PersonasCuentasBancarias",
                column: "EjecutadaCGEId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasCuentasBancarias_EnvioBNAId",
                table: "PersonasCuentasBancarias",
                column: "EnvioBNAId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasCuentasBancarias_PersonaId",
                table: "PersonasCuentasBancarias",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasCuentasBancarias_SucursalId",
                table: "PersonasCuentasBancarias",
                column: "SucursalId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PersonasCuentasBancarias");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_CargoGanancias",
                table: "ConceptosHaberes");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_RemunerativoGanancias",
                table: "ConceptosHaberes");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_SACAFIP",
                table: "ConceptosHaberes");
        }
    }
}
