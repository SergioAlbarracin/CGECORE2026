using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig701 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FichasSeguros",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Token = table.Column<string>(nullable: true),
                    PersonaId = table.Column<long>(nullable: true),
                    FechaHora = table.Column<DateTime>(nullable: false),
                    FirmaOlografica = table.Column<byte[]>(nullable: true),
                    PDF = table.Column<byte[]>(nullable: true),
                    Calle = table.Column<string>(nullable: true),
                    Numero = table.Column<string>(nullable: true),
                    Piso = table.Column<string>(nullable: true),
                    Departamento = table.Column<string>(nullable: true),
                    CodigoPostal = table.Column<string>(nullable: true),
                    Localidad = table.Column<string>(nullable: true),
                    Provincia = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FichasSeguros", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FichasSeguros_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FichaBeneficiarios",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CabeceraId = table.Column<int>(nullable: true),
                    ApellidoyNombres = table.Column<string>(nullable: true),
                    TipoyNumeroDocumento = table.Column<string>(nullable: true),
                    Parentesco = table.Column<string>(nullable: true),
                    Domicilio = table.Column<string>(nullable: true),
                    Porcentaje = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FichaBeneficiarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FichaBeneficiarios_FichasSeguros_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "FichasSeguros",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FichaBeneficiarios_CabeceraId",
                table: "FichaBeneficiarios",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_FichasSeguros_PersonaId",
                table: "FichasSeguros",
                column: "PersonaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FichaBeneficiarios");

            migrationBuilder.DropTable(
                name: "FichasSeguros");
        }
    }
}
