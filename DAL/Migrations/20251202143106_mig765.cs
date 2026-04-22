using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig765 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Viatico",
                table: "TiposLiquidacionesViaticos",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "NoDescuentaQuiebras",
                table: "TiposEmbargos",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Viatico",
                table: "TiposLiquidacionesViaticos");

            migrationBuilder.DropColumn(
                name: "NoDescuentaQuiebras",
                table: "TiposEmbargos");
        }
    }
}
