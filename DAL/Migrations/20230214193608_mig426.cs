using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig426 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BeneficiarioDNI",
                table: "LiquidacionesVarias",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CausanteCategoriaId",
                table: "LiquidacionesVarias",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SituacionRevista",
                table: "LiquidacionesVarias",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TelefonoContacto",
                table: "LiquidacionesVarias",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesVarias_CausanteCategoriaId",
                table: "LiquidacionesVarias",
                column: "CausanteCategoriaId");

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesVarias_Categorias_CausanteCategoriaId",
                table: "LiquidacionesVarias",
                column: "CausanteCategoriaId",
                principalTable: "Categorias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesVarias_Categorias_CausanteCategoriaId",
                table: "LiquidacionesVarias");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesVarias_CausanteCategoriaId",
                table: "LiquidacionesVarias");

            migrationBuilder.DropColumn(
                name: "BeneficiarioDNI",
                table: "LiquidacionesVarias");

            migrationBuilder.DropColumn(
                name: "CausanteCategoriaId",
                table: "LiquidacionesVarias");

            migrationBuilder.DropColumn(
                name: "SituacionRevista",
                table: "LiquidacionesVarias");

            migrationBuilder.DropColumn(
                name: "TelefonoContacto",
                table: "LiquidacionesVarias");
        }
    }
}
