using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig542 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeSuplementos",
                table: "TiposSituacionesEspeciales",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "SMVM",
                table: "TiposEmbargos",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PorcentajeSuplementos",
                table: "TiposSituacionesEspeciales");

            migrationBuilder.DropColumn(
                name: "SMVM",
                table: "TiposEmbargos");
        }
    }
}
