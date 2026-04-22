using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig291 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CodigoBNATR",
                table: "TiposDocumento",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConvenioTR",
                table: "DatosBNA",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CodigoBNATR",
                table: "TiposDocumento");

            migrationBuilder.DropColumn(
                name: "ConvenioTR",
                table: "DatosBNA");
        }
    }
}
