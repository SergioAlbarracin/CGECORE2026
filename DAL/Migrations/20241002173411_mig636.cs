using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig636 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "FinalizaHaberesMonedaExtranjera",
                table: "PersonasExterior",
                nullable: true,
                oldClrType: typeof(DateTime));

            migrationBuilder.AddColumn<DateTime>(
                name: "IniciaHaberesMonedaExtranjera",
                table: "PersonasExterior",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IniciaHaberesMonedaExtranjera",
                table: "PersonasExterior");

            migrationBuilder.AlterColumn<DateTime>(
                name: "FinalizaHaberesMonedaExtranjera",
                table: "PersonasExterior",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldNullable: true);
        }
    }
}
