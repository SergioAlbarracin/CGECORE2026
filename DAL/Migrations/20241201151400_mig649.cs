using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig649 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReferenciaId",
                table: "PersonasEventos",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEventos_ReferenciaId",
                table: "PersonasEventos",
                column: "ReferenciaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PersonasEventos_ReferenciaId",
                table: "PersonasEventos");

            migrationBuilder.DropColumn(
                name: "ReferenciaId",
                table: "PersonasEventos");
        }
    }
}
