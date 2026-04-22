using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig145 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Categorias_TiposPlantas_PlantaId",
                table: "Categorias");

            migrationBuilder.DropIndex(
                name: "IX_Categorias_PlantaId",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "NumeroFichaSeguro",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "PlantaId",
                table: "Categorias");

            migrationBuilder.AddColumn<int>(
                name: "NumeroFichaSeguro",
                table: "Personas",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PlantaId",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personas_PlantaId",
                table: "Personas",
                column: "PlantaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_TiposPlantas_PlantaId",
                table: "Personas",
                column: "PlantaId",
                principalTable: "TiposPlantas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_TiposPlantas_PlantaId",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_PlantaId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "NumeroFichaSeguro",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "PlantaId",
                table: "Personas");

            migrationBuilder.AddColumn<int>(
                name: "NumeroFichaSeguro",
                table: "Categorias",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PlantaId",
                table: "Categorias",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_PlantaId",
                table: "Categorias",
                column: "PlantaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Categorias_TiposPlantas_PlantaId",
                table: "Categorias",
                column: "PlantaId",
                principalTable: "TiposPlantas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
