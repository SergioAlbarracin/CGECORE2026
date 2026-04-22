using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig195 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TiposBinariosPersonas",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    Obligatorio = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposBinariosPersonas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PersonasBinarios",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    PersonaId = table.Column<long>(nullable: true),
                    TipoId = table.Column<int>(nullable: true),
                    Descripcion = table.Column<string>(nullable: true),
                    FechaHora = table.Column<DateTime>(nullable: false),
                    Binario = table.Column<byte[]>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonasBinarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonasBinarios_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonasBinarios_TiposBinariosPersonas_TipoId",
                        column: x => x.TipoId,
                        principalTable: "TiposBinariosPersonas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonasBinarios_PersonaId",
                table: "PersonasBinarios",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasBinarios_TipoId",
                table: "PersonasBinarios",
                column: "TipoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PersonasBinarios");

            migrationBuilder.DropTable(
                name: "TiposBinariosPersonas");
        }
    }
}
