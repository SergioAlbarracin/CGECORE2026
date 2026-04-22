using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig164 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ColorId",
                table: "Novedades",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Colores",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Colores", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Novedades_ColorId",
                table: "Novedades",
                column: "ColorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Novedades_Colores_ColorId",
                table: "Novedades",
                column: "ColorId",
                principalTable: "Colores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Novedades_Colores_ColorId",
                table: "Novedades");

            migrationBuilder.DropTable(
                name: "Colores");

            migrationBuilder.DropIndex(
                name: "IX_Novedades_ColorId",
                table: "Novedades");

            migrationBuilder.DropColumn(
                name: "ColorId",
                table: "Novedades");
        }
    }
}
