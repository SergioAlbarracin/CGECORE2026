using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig303 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "BajaBeneficiario",
                table: "PersonasSeguros",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObservacionesBaja",
                table: "PersonasSeguros",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BajaBeneficiario",
                table: "PersonasSeguros");

            migrationBuilder.DropColumn(
                name: "ObservacionesBaja",
                table: "PersonasSeguros");
        }
    }
}
