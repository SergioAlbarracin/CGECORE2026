using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig630 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Calcula10A",
                table: "TiposGastosRepresentacion",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CodigoIAF",
                table: "TiposGastosRepresentacion",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MonedaSueldoPaisId",
                table: "PersonasExterior",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonasExterior_MonedaSueldoPaisId",
                table: "PersonasExterior",
                column: "MonedaSueldoPaisId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasExterior_Monedas_MonedaSueldoPaisId",
                table: "PersonasExterior",
                column: "MonedaSueldoPaisId",
                principalTable: "Monedas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasExterior_Monedas_MonedaSueldoPaisId",
                table: "PersonasExterior");

            migrationBuilder.DropIndex(
                name: "IX_PersonasExterior_MonedaSueldoPaisId",
                table: "PersonasExterior");

            migrationBuilder.DropColumn(
                name: "Calcula10A",
                table: "TiposGastosRepresentacion");

            migrationBuilder.DropColumn(
                name: "CodigoIAF",
                table: "TiposGastosRepresentacion");

            migrationBuilder.DropColumn(
                name: "MonedaSueldoPaisId",
                table: "PersonasExterior");
        }
    }
}
