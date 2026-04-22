using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig620 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CambioDolar",
                table: "LiquidacionesMensuales",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "EmbajadoresCabecera",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Desde = table.Column<DateTime>(nullable: false),
                    Hasta = table.Column<DateTime>(nullable: false),
                    Descripcion = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmbajadoresCabecera", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmbajadoresRenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CabeceraId = table.Column<int>(nullable: true),
                    PaisId = table.Column<int>(nullable: true),
                    Importe = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmbajadoresRenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmbajadoresRenglones_EmbajadoresCabecera_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "EmbajadoresCabecera",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmbajadoresRenglones_Paises_PaisId",
                        column: x => x.PaisId,
                        principalTable: "Paises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmbajadoresRenglones_CabeceraId",
                table: "EmbajadoresRenglones",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_EmbajadoresRenglones_PaisId",
                table: "EmbajadoresRenglones",
                column: "PaisId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmbajadoresRenglones");

            migrationBuilder.DropTable(
                name: "EmbajadoresCabecera");

            migrationBuilder.DropColumn(
                name: "CambioDolar",
                table: "LiquidacionesMensuales");
        }
    }
}
