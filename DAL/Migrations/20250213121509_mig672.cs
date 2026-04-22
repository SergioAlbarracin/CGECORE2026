using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig672 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NivelEstudioId",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TituloAlcanzado",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "NivelEstudios",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NivelEstudios", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Personas_NivelEstudioId",
                table: "Personas",
                column: "NivelEstudioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_NivelEstudios_NivelEstudioId",
                table: "Personas",
                column: "NivelEstudioId",
                principalTable: "NivelEstudios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_NivelEstudios_NivelEstudioId",
                table: "Personas");

            migrationBuilder.DropTable(
                name: "NivelEstudios");

            migrationBuilder.DropIndex(
                name: "IX_Personas_NivelEstudioId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "NivelEstudioId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "TituloAlcanzado",
                table: "Personas");
        }
    }
}
