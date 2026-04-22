using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig645 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoriaExteriorId",
                table: "PersonasExterior",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonasExterior_CategoriaExteriorId",
                table: "PersonasExterior",
                column: "CategoriaExteriorId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasExterior_Categorias_CategoriaExteriorId",
                table: "PersonasExterior",
                column: "CategoriaExteriorId",
                principalTable: "Categorias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasExterior_Categorias_CategoriaExteriorId",
                table: "PersonasExterior");

            migrationBuilder.DropIndex(
                name: "IX_PersonasExterior_CategoriaExteriorId",
                table: "PersonasExterior");

            migrationBuilder.DropColumn(
                name: "CategoriaExteriorId",
                table: "PersonasExterior");
        }
    }
}
