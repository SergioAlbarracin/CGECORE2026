using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig437 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipoDocenteCargoId",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TiposDocentesCargo",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposDocentesCargo", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Personas_TipoDocenteCargoId",
                table: "Personas",
                column: "TipoDocenteCargoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_TiposDocentesCargo_TipoDocenteCargoId",
                table: "Personas",
                column: "TipoDocenteCargoId",
                principalTable: "TiposDocentesCargo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_TiposDocentesCargo_TipoDocenteCargoId",
                table: "Personas");

            migrationBuilder.DropTable(
                name: "TiposDocentesCargo");

            migrationBuilder.DropIndex(
                name: "IX_Personas_TipoDocenteCargoId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "TipoDocenteCargoId",
                table: "Personas");
        }
    }
}
