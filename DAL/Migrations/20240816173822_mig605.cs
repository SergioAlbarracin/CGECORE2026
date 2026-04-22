using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig605 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Binario",
                table: "AnexosDGAF",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Excel",
                table: "AnexosDGAF",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PDF",
                table: "AnexosDGAF",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "VistaPrevia",
                table: "AnexosDGAF",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Binario",
                table: "AnexosDGAF");

            migrationBuilder.DropColumn(
                name: "Excel",
                table: "AnexosDGAF");

            migrationBuilder.DropColumn(
                name: "PDF",
                table: "AnexosDGAF");

            migrationBuilder.DropColumn(
                name: "VistaPrevia",
                table: "AnexosDGAF");
        }
    }
}
