using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig230 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CantidadHorasDocente",
                table: "Personas",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Valor88DocenteCargo1",
                table: "EscalasCabecera",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Valor88DocenteCargo2",
                table: "EscalasCabecera",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Valor88Hora",
                table: "EscalasCabecera",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CantidadHorasDocente",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "Valor88DocenteCargo1",
                table: "EscalasCabecera");

            migrationBuilder.DropColumn(
                name: "Valor88DocenteCargo2",
                table: "EscalasCabecera");

            migrationBuilder.DropColumn(
                name: "Valor88Hora",
                table: "EscalasCabecera");
        }
    }
}
