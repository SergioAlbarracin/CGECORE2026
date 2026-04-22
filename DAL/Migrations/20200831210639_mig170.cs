using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig170 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ViaticosDocumentos_TipoDocumentoViatico_TipoId",
                table: "ViaticosDocumentos");

            migrationBuilder.DropForeignKey(
                name: "FK_ViaticosDocumentos_ViaticosCabecera_ViaticosCabeceraId",
                table: "ViaticosDocumentos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TipoDocumentoViatico",
                table: "TipoDocumentoViatico");

            migrationBuilder.RenameTable(
                name: "TipoDocumentoViatico",
                newName: "tipoDocumentoViatico");

            migrationBuilder.RenameColumn(
                name: "ViaticosCabeceraId",
                table: "ViaticosDocumentos",
                newName: "ViaticoCabeceraId");

            migrationBuilder.RenameIndex(
                name: "IX_ViaticosDocumentos_ViaticosCabeceraId",
                table: "ViaticosDocumentos",
                newName: "IX_ViaticosDocumentos_ViaticoCabeceraId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_ViaticosDocumentos_ViaticosCabecera_ViaticoCabeceraId",
                table: "ViaticosDocumentos",
                column: "ViaticoCabeceraId",
                principalTable: "ViaticosCabecera",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ViaticosDocumentos_tipoDocumentoViatico_TipoId",
                table: "ViaticosDocumentos");

            migrationBuilder.DropForeignKey(
                name: "FK_ViaticosDocumentos_ViaticosCabecera_ViaticoCabeceraId",
                table: "ViaticosDocumentos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tipoDocumentoViatico",
                table: "tipoDocumentoViatico");

            migrationBuilder.RenameTable(
                name: "tipoDocumentoViatico",
                newName: "TipoDocumentoViatico");

            migrationBuilder.RenameColumn(
                name: "ViaticoCabeceraId",
                table: "ViaticosDocumentos",
                newName: "ViaticosCabeceraId");

            migrationBuilder.RenameIndex(
                name: "IX_ViaticosDocumentos_ViaticoCabeceraId",
                table: "ViaticosDocumentos",
                newName: "IX_ViaticosDocumentos_ViaticosCabeceraId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_ViaticosDocumentos_ViaticosCabecera_ViaticosCabeceraId",
                table: "ViaticosDocumentos",
                column: "ViaticosCabeceraId",
                principalTable: "ViaticosCabecera",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
