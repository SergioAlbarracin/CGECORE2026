using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig12 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Ejercicio",
                table: "CertificacionesGanancias",
                nullable: false,
                oldClrType: typeof(decimal));

            migrationBuilder.AddColumn<string>(
                name: "Descripcion",
                table: "CertificacionesGanancias",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Descripcion",
                table: "CertificacionesGanancias");

            migrationBuilder.AlterColumn<decimal>(
                name: "Ejercicio",
                table: "CertificacionesGanancias",
                nullable: false,
                oldClrType: typeof(int));
        }
    }
}
