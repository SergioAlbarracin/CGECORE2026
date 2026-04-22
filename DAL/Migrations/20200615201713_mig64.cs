using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig64 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PerfilSAFId",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PerfilesSAF",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    ModuloId = table.Column<int>(nullable: false),
                    Nivel = table.Column<int>(nullable: false),
                    Local = table.Column<bool>(nullable: false),
                    MenuViaticos = table.Column<bool>(nullable: false),
                    MenuDocumentos = table.Column<bool>(nullable: false),
                    MenuCGE = table.Column<bool>(nullable: false),
                    MenuAdministrador = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerfilesSAF", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Personas_PerfilSAFId",
                table: "Personas",
                column: "PerfilSAFId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_PerfilesSAF_PerfilSAFId",
                table: "Personas",
                column: "PerfilSAFId",
                principalTable: "PerfilesSAF",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_PerfilesSAF_PerfilSAFId",
                table: "Personas");

            migrationBuilder.DropTable(
                name: "PerfilesSAF");

            migrationBuilder.DropIndex(
                name: "IX_Personas_PerfilSAFId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "PerfilSAFId",
                table: "Personas");
        }
    }
}
