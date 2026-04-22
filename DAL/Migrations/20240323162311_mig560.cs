using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig560 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EventoSoloCGE",
                table: "ColoresEventosCalendario");

            migrationBuilder.AddColumn<bool>(
                name: "EventoSoloCGE",
                table: "EventosCalendario",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EventoSoloCGE",
                table: "EventosCalendario");

            migrationBuilder.AddColumn<string>(
                name: "EventoSoloCGE",
                table: "ColoresEventosCalendario",
                nullable: true);
        }
    }
}
