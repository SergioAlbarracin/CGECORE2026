using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig171 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ViaticosDocumentos_tipoDocumentoViatico_TipoId",
                table: "ViaticosDocumentos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tipoDocumentoViatico",
                table: "tipoDocumentoViatico");

            migrationBuilder.RenameTable(
                name: "tipoDocumentoViatico",
                newName: "TipoDocumentoViatico");

            migrationBuilder.AddColumn<string>(
                name: "NombreArchivo",
                table: "ViaticosDocumentos",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TipoDocumentoViatico",
                table: "TipoDocumentoViatico",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ViaticosDocumentos_TipoDocumentoViatico_TipoId",
                table: "ViaticosDocumentos",
                column: "TipoId",
                principalTable: "TipoDocumentoViatico",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ViaticosDocumentos_TipoDocumentoViatico_TipoId",
                table: "ViaticosDocumentos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TipoDocumentoViatico",
                table: "TipoDocumentoViatico");

            migrationBuilder.DropColumn(
                name: "NombreArchivo",
                table: "ViaticosDocumentos");

            migrationBuilder.RenameTable(
                name: "TipoDocumentoViatico",
                newName: "tipoDocumentoViatico");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tipoDocumentoViatico",
                table: "tipoDocumentoViatico",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ViaticosDocumentos_tipoDocumentoViatico_TipoId",
                table: "ViaticosDocumentos",
                column: "TipoId",
                principalTable: "tipoDocumentoViatico",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
