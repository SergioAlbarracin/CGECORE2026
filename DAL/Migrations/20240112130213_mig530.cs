using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig530 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TiposTitulos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    Instituto = table.Column<string>(nullable: true),
                    Fecha = table.Column<DateTime>(nullable: true),
                    FechaBaja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposTitulos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PersonasTitulos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    PersonaId = table.Column<long>(nullable: true),
                    TipoTituloId = table.Column<int>(nullable: true),
                    TituloObtenido = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonasTitulos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonasTitulos_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasTitulos_TiposTitulos_TipoTituloId",
                        column: x => x.TipoTituloId,
                        principalTable: "TiposTitulos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonasTitulos_PersonaId",
                table: "PersonasTitulos",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasTitulos_TipoTituloId",
                table: "PersonasTitulos",
                column: "TipoTituloId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PersonasTitulos");

            migrationBuilder.DropTable(
                name: "TiposTitulos");
        }
    }
}
