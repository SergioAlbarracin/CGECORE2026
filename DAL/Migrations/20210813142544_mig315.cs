using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig315 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoriaId",
                table: "TiposSegurosRenglones",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AmparoFamiliar",
                table: "TiposSegurosCabecera",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CuotaInicial",
                table: "PersonasSeguros",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_TiposSegurosRenglones_CategoriaId",
                table: "TiposSegurosRenglones",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_Anulado",
                table: "Prestamos",
                column: "Anulado");

            migrationBuilder.AddForeignKey(
                name: "FK_TiposSegurosRenglones_Categorias_CategoriaId",
                table: "TiposSegurosRenglones",
                column: "CategoriaId",
                principalTable: "Categorias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TiposSegurosRenglones_Categorias_CategoriaId",
                table: "TiposSegurosRenglones");

            migrationBuilder.DropIndex(
                name: "IX_TiposSegurosRenglones_CategoriaId",
                table: "TiposSegurosRenglones");

            migrationBuilder.DropIndex(
                name: "IX_Prestamos_Anulado",
                table: "Prestamos");

            migrationBuilder.DropColumn(
                name: "CategoriaId",
                table: "TiposSegurosRenglones");

            migrationBuilder.DropColumn(
                name: "AmparoFamiliar",
                table: "TiposSegurosCabecera");

            migrationBuilder.DropColumn(
                name: "CuotaInicial",
                table: "PersonasSeguros");
        }
    }
}
