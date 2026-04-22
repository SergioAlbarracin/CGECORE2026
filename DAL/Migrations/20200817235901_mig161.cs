using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig161 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LocalidadCCDId",
                table: "Unidades",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Localidades",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Localidades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Distancias",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    LocalidadOrigenId = table.Column<int>(nullable: true),
                    LocalidadDestinoId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Distancias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Distancias_Localidades_LocalidadDestinoId",
                        column: x => x.LocalidadDestinoId,
                        principalTable: "Localidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Distancias_Localidades_LocalidadOrigenId",
                        column: x => x.LocalidadOrigenId,
                        principalTable: "Localidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Unidades_LocalidadCCDId",
                table: "Unidades",
                column: "LocalidadCCDId");

            migrationBuilder.CreateIndex(
                name: "IX_Distancias_LocalidadDestinoId",
                table: "Distancias",
                column: "LocalidadDestinoId");

            migrationBuilder.CreateIndex(
                name: "IX_Distancias_LocalidadOrigenId",
                table: "Distancias",
                column: "LocalidadOrigenId");

            migrationBuilder.AddForeignKey(
                name: "FK_Unidades_Localidades_LocalidadCCDId",
                table: "Unidades",
                column: "LocalidadCCDId",
                principalTable: "Localidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Unidades_Localidades_LocalidadCCDId",
                table: "Unidades");

            migrationBuilder.DropTable(
                name: "Distancias");

            migrationBuilder.DropTable(
                name: "Localidades");

            migrationBuilder.DropIndex(
                name: "IX_Unidades_LocalidadCCDId",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "LocalidadCCDId",
                table: "Unidades");
        }
    }
}
