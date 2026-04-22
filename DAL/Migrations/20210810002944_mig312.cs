using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig312 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CodigoIAF",
                table: "TiposDocumento",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "Retirados",
                table: "Entidades",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CodigoIAF",
                table: "Categorias",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CodigoIAF",
                table: "TiposDocumento");

            migrationBuilder.DropColumn(
                name: "Retirados",
                table: "Entidades");

            migrationBuilder.DropColumn(
                name: "CodigoIAF",
                table: "Categorias");
        }
    }
}
