using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig301 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipoSeguroId",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TiposSegurosCabecera",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Descripcion = table.Column<string>(nullable: true),
                    Desde = table.Column<DateTime>(nullable: false),
                    Hasta = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposSegurosCabecera", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposSegurosRenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CabeceraId = table.Column<int>(nullable: true),
                    Nombre = table.Column<string>(nullable: true),
                    Poliza = table.Column<decimal>(nullable: false),
                    Cuota = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposSegurosRenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TiposSegurosRenglones_TiposSegurosCabecera_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "TiposSegurosCabecera",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonasSeguros_TipoSeguroId",
                table: "PersonasSeguros",
                column: "TipoSeguroId");

            migrationBuilder.CreateIndex(
                name: "IX_TiposSegurosRenglones_CabeceraId",
                table: "TiposSegurosRenglones",
                column: "CabeceraId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasSeguros_TiposSegurosRenglones_TipoSeguroId",
                table: "PersonasSeguros",
                column: "TipoSeguroId",
                principalTable: "TiposSegurosRenglones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasSeguros_TiposSegurosRenglones_TipoSeguroId",
                table: "PersonasSeguros");

            migrationBuilder.DropTable(
                name: "TiposSegurosRenglones");

            migrationBuilder.DropTable(
                name: "TiposSegurosCabecera");

            migrationBuilder.DropIndex(
                name: "IX_PersonasSeguros_TipoSeguroId",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "TipoSeguroId",
                table: "PersonasSeguros");
        }
    }
}
