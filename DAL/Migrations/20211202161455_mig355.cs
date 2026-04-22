using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig355 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipoDocenteId",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TiposDocentes",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Codigo = table.Column<int>(nullable: false),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposDocentes", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Personas_TipoDocenteId",
                table: "Personas",
                column: "TipoDocenteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_TiposDocentes_TipoDocenteId",
                table: "Personas",
                column: "TipoDocenteId",
                principalTable: "TiposDocentes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_TiposDocentes_TipoDocenteId",
                table: "Personas");

            migrationBuilder.DropTable(
                name: "TiposDocentes");

            migrationBuilder.DropIndex(
                name: "IX_Personas_TipoDocenteId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "TipoDocenteId",
                table: "Personas");
        }
    }
}
