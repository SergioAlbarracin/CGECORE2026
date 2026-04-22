using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig788 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AnexoId",
                table: "EstructurasProgramaticas",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Anexos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Anexos", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EstructurasProgramaticas_AnexoId",
                table: "EstructurasProgramaticas",
                column: "AnexoId");

            migrationBuilder.AddForeignKey(
                name: "FK_EstructurasProgramaticas_Anexos_AnexoId",
                table: "EstructurasProgramaticas",
                column: "AnexoId",
                principalTable: "Anexos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EstructurasProgramaticas_Anexos_AnexoId",
                table: "EstructurasProgramaticas");

            migrationBuilder.DropTable(
                name: "Anexos");

            migrationBuilder.DropIndex(
                name: "IX_EstructurasProgramaticas_AnexoId",
                table: "EstructurasProgramaticas");

            migrationBuilder.DropColumn(
                name: "AnexoId",
                table: "EstructurasProgramaticas");
        }
    }
}
