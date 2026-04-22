using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig710 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "SoloMensaje",
                table: "Avisos",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "AvisosRenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AvisoId = table.Column<int>(nullable: true),
                    PersonaId = table.Column<long>(nullable: true),
                    FechaEnviado = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AvisosRenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AvisosRenglones_Avisos_AvisoId",
                        column: x => x.AvisoId,
                        principalTable: "Avisos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AvisosRenglones_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AvisosRenglones_AvisoId",
                table: "AvisosRenglones",
                column: "AvisoId");

            migrationBuilder.CreateIndex(
                name: "IX_AvisosRenglones_PersonaId",
                table: "AvisosRenglones",
                column: "PersonaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AvisosRenglones");

            migrationBuilder.DropColumn(
                name: "SoloMensaje",
                table: "Avisos");
        }
    }
}
