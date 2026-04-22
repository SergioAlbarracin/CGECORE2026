using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig246 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bancos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    CodigoBCRA = table.Column<string>(nullable: true),
                    FechaBaja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bancos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposEmbargos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    ConceptoId = table.Column<int>(nullable: true),
                    FechaBaja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposEmbargos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TiposEmbargos_ConceptosHaberes_ConceptoId",
                        column: x => x.ConceptoId,
                        principalTable: "ConceptosHaberes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PersonasEmbargos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    PersonaId = table.Column<long>(nullable: true),
                    TipoId = table.Column<int>(nullable: true),
                    Autos = table.Column<string>(nullable: true),
                    Juzgado = table.Column<string>(nullable: true),
                    Juez = table.Column<string>(nullable: true),
                    Desde = table.Column<DateTime>(nullable: true),
                    Hasta = table.Column<DateTime>(nullable: true),
                    CuotaFija = table.Column<decimal>(nullable: false),
                    MontoTotal = table.Column<decimal>(nullable: false),
                    PorcentajeBruto = table.Column<decimal>(nullable: false),
                    PorcentajeSAC = table.Column<decimal>(nullable: false),
                    BancoId = table.Column<int>(nullable: true),
                    CBU = table.Column<string>(nullable: true),
                    Apellido = table.Column<string>(nullable: true),
                    Nombres = table.Column<string>(nullable: true),
                    Domicilio = table.Column<string>(nullable: true),
                    Telefono = table.Column<string>(nullable: true),
                    eMail = table.Column<string>(nullable: true),
                    RazonSocial = table.Column<string>(nullable: true),
                    CUIT = table.Column<long>(nullable: false),
                    FechaBaja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonasEmbargos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonasEmbargos_Bancos_BancoId",
                        column: x => x.BancoId,
                        principalTable: "Bancos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasEmbargos_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasEmbargos_TiposEmbargos_TipoId",
                        column: x => x.TipoId,
                        principalTable: "TiposEmbargos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEmbargos_BancoId",
                table: "PersonasEmbargos",
                column: "BancoId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEmbargos_PersonaId",
                table: "PersonasEmbargos",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEmbargos_TipoId",
                table: "PersonasEmbargos",
                column: "TipoId");

            migrationBuilder.CreateIndex(
                name: "IX_TiposEmbargos_ConceptoId",
                table: "TiposEmbargos",
                column: "ConceptoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PersonasEmbargos");

            migrationBuilder.DropTable(
                name: "Bancos");

            migrationBuilder.DropTable(
                name: "TiposEmbargos");
        }
    }
}
