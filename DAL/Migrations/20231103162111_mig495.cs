using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig495 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipoBancoId",
                table: "PersonasEmbargos",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TipoBancoEmvargo",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoBancoEmvargo", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEmbargos_TipoBancoId",
                table: "PersonasEmbargos",
                column: "TipoBancoId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasEmbargos_TipoBancoEmvargo_TipoBancoId",
                table: "PersonasEmbargos",
                column: "TipoBancoId",
                principalTable: "TipoBancoEmvargo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasEmbargos_TipoBancoEmvargo_TipoBancoId",
                table: "PersonasEmbargos");

            migrationBuilder.DropTable(
                name: "TipoBancoEmvargo");

            migrationBuilder.DropIndex(
                name: "IX_PersonasEmbargos_TipoBancoId",
                table: "PersonasEmbargos");

            migrationBuilder.DropColumn(
                name: "TipoBancoId",
                table: "PersonasEmbargos");
        }
    }
}
