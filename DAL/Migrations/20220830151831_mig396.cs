using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig396 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NielEscolaridadId",
                table: "Familiares",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "NivelesEscolaridad",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NivelesEscolaridad", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Familiares_NielEscolaridadId",
                table: "Familiares",
                column: "NielEscolaridadId");

            migrationBuilder.AddForeignKey(
                name: "FK_Familiares_NivelesEscolaridad_NielEscolaridadId",
                table: "Familiares",
                column: "NielEscolaridadId",
                principalTable: "NivelesEscolaridad",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Familiares_NivelesEscolaridad_NielEscolaridadId",
                table: "Familiares");

            migrationBuilder.DropTable(
                name: "NivelesEscolaridad");

            migrationBuilder.DropIndex(
                name: "IX_Familiares_NielEscolaridadId",
                table: "Familiares");

            migrationBuilder.DropColumn(
                name: "NielEscolaridadId",
                table: "Familiares");
        }
    }
}
