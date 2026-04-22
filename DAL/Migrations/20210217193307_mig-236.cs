using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig236 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Poliza932",
                table: "EscalasRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Poliza935",
                table: "EscalasRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Poliza9352",
                table: "EscalasRenglones",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Poliza932",
                table: "EscalasRenglones");

            migrationBuilder.DropColumn(
                name: "Poliza935",
                table: "EscalasRenglones");

            migrationBuilder.DropColumn(
                name: "Poliza9352",
                table: "EscalasRenglones");
        }
    }
}
