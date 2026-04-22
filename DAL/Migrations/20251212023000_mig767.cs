using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig767 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "NumeroConvenioEntidad",
                table: "Prestamos",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_NumeroConvenioEntidad",
                table: "Prestamos",
                column: "NumeroConvenioEntidad");

            migrationBuilder.CreateIndex(
                name: "IX_Personas_Baja",
                table: "Personas",
                column: "Baja");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Prestamos_NumeroConvenioEntidad",
                table: "Prestamos");

            migrationBuilder.DropIndex(
                name: "IX_Personas_Baja",
                table: "Personas");

            migrationBuilder.AlterColumn<string>(
                name: "NumeroConvenioEntidad",
                table: "Prestamos",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
