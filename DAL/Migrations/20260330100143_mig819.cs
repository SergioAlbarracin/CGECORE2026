using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig819 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipoDocumentoId",
                table: "DocumentosValidacion",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosValidacion_TipoDocumentoId",
                table: "DocumentosValidacion",
                column: "TipoDocumentoId");

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentosValidacion_TiposDocumentosValidacion_TipoDocumentoId",
                table: "DocumentosValidacion",
                column: "TipoDocumentoId",
                principalTable: "TiposDocumentosValidacion",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DocumentosValidacion_TiposDocumentosValidacion_TipoDocumentoId",
                table: "DocumentosValidacion");

            migrationBuilder.DropIndex(
                name: "IX_DocumentosValidacion_TipoDocumentoId",
                table: "DocumentosValidacion");

            migrationBuilder.DropColumn(
                name: "TipoDocumentoId",
                table: "DocumentosValidacion");
        }
    }
}
