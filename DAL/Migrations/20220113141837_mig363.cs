using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig363 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UnidadId",
                table: "ActividadesInternas",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ActividadesInternas_UnidadId",
                table: "ActividadesInternas",
                column: "UnidadId");

            migrationBuilder.AddForeignKey(
                name: "FK_ActividadesInternas_Unidades_UnidadId",
                table: "ActividadesInternas",
                column: "UnidadId",
                principalTable: "Unidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActividadesInternas_Unidades_UnidadId",
                table: "ActividadesInternas");

            migrationBuilder.DropIndex(
                name: "IX_ActividadesInternas_UnidadId",
                table: "ActividadesInternas");

            migrationBuilder.DropColumn(
                name: "UnidadId",
                table: "ActividadesInternas");
        }
    }
}
