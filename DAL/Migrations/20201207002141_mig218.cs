using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig218 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ZonaId",
                table: "Unidades",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ZonasUnidades",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ZonasUnidades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EscalasAlquileres",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Desde = table.Column<int>(nullable: false),
                    Hasta = table.Column<int>(nullable: false),
                    GradoId = table.Column<int>(nullable: true),
                    NivelId = table.Column<int>(nullable: true),
                    ImporteTope = table.Column<decimal>(nullable: false),
                    ZonaId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EscalasAlquileres", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EscalasAlquileres_Categorias_GradoId",
                        column: x => x.GradoId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EscalasAlquileres_NivelesAlquileres_NivelId",
                        column: x => x.NivelId,
                        principalTable: "NivelesAlquileres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EscalasAlquileres_ZonasUnidades_ZonaId",
                        column: x => x.ZonaId,
                        principalTable: "ZonasUnidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Unidades_ZonaId",
                table: "Unidades",
                column: "ZonaId");

            migrationBuilder.CreateIndex(
                name: "IX_EscalasAlquileres_GradoId",
                table: "EscalasAlquileres",
                column: "GradoId");

            migrationBuilder.CreateIndex(
                name: "IX_EscalasAlquileres_NivelId",
                table: "EscalasAlquileres",
                column: "NivelId");

            migrationBuilder.CreateIndex(
                name: "IX_EscalasAlquileres_ZonaId",
                table: "EscalasAlquileres",
                column: "ZonaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Unidades_ZonasUnidades_ZonaId",
                table: "Unidades",
                column: "ZonaId",
                principalTable: "ZonasUnidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Unidades_ZonasUnidades_ZonaId",
                table: "Unidades");

            migrationBuilder.DropTable(
                name: "EscalasAlquileres");

            migrationBuilder.DropTable(
                name: "ZonasUnidades");

            migrationBuilder.DropIndex(
                name: "IX_Unidades_ZonaId",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "ZonaId",
                table: "Unidades");
        }
    }
}
