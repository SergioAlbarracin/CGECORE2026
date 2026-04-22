using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig258 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CodigoAFIP",
                table: "TiposDocumentoAFIP",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Denominacion",
                table: "PresentacionesGananciasDeducciones",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Descripcion",
                table: "PresentacionesGananciasDeducciones",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroDocumento",
                table: "PresentacionesGananciasDeducciones",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Cuil",
                table: "Personas",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CodigoAFIP",
                table: "ParentescosAFIP",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CodigoAFIP",
                table: "ConceptosDeducciones",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_PresentacionesGanancias_Ejercicio",
                table: "PresentacionesGanancias",
                column: "Ejercicio");

            migrationBuilder.CreateIndex(
                name: "IX_Personas_Cuil",
                table: "Personas",
                column: "Cuil");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PresentacionesGanancias_Ejercicio",
                table: "PresentacionesGanancias");

            migrationBuilder.DropIndex(
                name: "IX_Personas_Cuil",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "CodigoAFIP",
                table: "TiposDocumentoAFIP");

            migrationBuilder.DropColumn(
                name: "Denominacion",
                table: "PresentacionesGananciasDeducciones");

            migrationBuilder.DropColumn(
                name: "Descripcion",
                table: "PresentacionesGananciasDeducciones");

            migrationBuilder.DropColumn(
                name: "NumeroDocumento",
                table: "PresentacionesGananciasDeducciones");

            migrationBuilder.DropColumn(
                name: "CodigoAFIP",
                table: "ParentescosAFIP");

            migrationBuilder.DropColumn(
                name: "CodigoAFIP",
                table: "ConceptosDeducciones");

            migrationBuilder.AlterColumn<string>(
                name: "Cuil",
                table: "Personas",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
