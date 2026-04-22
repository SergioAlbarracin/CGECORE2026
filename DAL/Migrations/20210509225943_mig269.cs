using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig269 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "PersonasCuentasBancarias",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "PersonasCuentasBancarias");
        }
    }
}
