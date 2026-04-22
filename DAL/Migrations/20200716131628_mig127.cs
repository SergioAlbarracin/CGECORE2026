using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig127 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CircuitosControlViaticos_Unidades_ContralorId",
                table: "CircuitosControlViaticos");

            migrationBuilder.DropForeignKey(
                name: "FK_CircuitosControlViaticos_SAF_PagadorId",
                table: "CircuitosControlViaticos");

            migrationBuilder.DropForeignKey(
                name: "FK_CircuitosControlViaticos_Unidades_UnidadId",
                table: "CircuitosControlViaticos");

            migrationBuilder.RenameColumn(
                name: "UnidadId",
                table: "CircuitosControlViaticos",
                newName: "UnidadContralorId");

            migrationBuilder.RenameColumn(
                name: "PagadorId",
                table: "CircuitosControlViaticos",
                newName: "SafPagadorId");

            migrationBuilder.RenameColumn(
                name: "ContralorId",
                table: "CircuitosControlViaticos",
                newName: "SafOrigenId");

            migrationBuilder.RenameIndex(
                name: "IX_CircuitosControlViaticos_UnidadId",
                table: "CircuitosControlViaticos",
                newName: "IX_CircuitosControlViaticos_UnidadContralorId");

            migrationBuilder.RenameIndex(
                name: "IX_CircuitosControlViaticos_PagadorId",
                table: "CircuitosControlViaticos",
                newName: "IX_CircuitosControlViaticos_SafPagadorId");

            migrationBuilder.RenameIndex(
                name: "IX_CircuitosControlViaticos_ContralorId",
                table: "CircuitosControlViaticos",
                newName: "IX_CircuitosControlViaticos_SafOrigenId");

            migrationBuilder.AddForeignKey(
                name: "FK_CircuitosControlViaticos_SAF_SafOrigenId",
                table: "CircuitosControlViaticos",
                column: "SafOrigenId",
                principalTable: "SAF",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CircuitosControlViaticos_SAF_SafPagadorId",
                table: "CircuitosControlViaticos",
                column: "SafPagadorId",
                principalTable: "SAF",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CircuitosControlViaticos_Unidades_UnidadContralorId",
                table: "CircuitosControlViaticos",
                column: "UnidadContralorId",
                principalTable: "Unidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CircuitosControlViaticos_SAF_SafOrigenId",
                table: "CircuitosControlViaticos");

            migrationBuilder.DropForeignKey(
                name: "FK_CircuitosControlViaticos_SAF_SafPagadorId",
                table: "CircuitosControlViaticos");

            migrationBuilder.DropForeignKey(
                name: "FK_CircuitosControlViaticos_Unidades_UnidadContralorId",
                table: "CircuitosControlViaticos");

            migrationBuilder.RenameColumn(
                name: "UnidadContralorId",
                table: "CircuitosControlViaticos",
                newName: "UnidadId");

            migrationBuilder.RenameColumn(
                name: "SafPagadorId",
                table: "CircuitosControlViaticos",
                newName: "PagadorId");

            migrationBuilder.RenameColumn(
                name: "SafOrigenId",
                table: "CircuitosControlViaticos",
                newName: "ContralorId");

            migrationBuilder.RenameIndex(
                name: "IX_CircuitosControlViaticos_UnidadContralorId",
                table: "CircuitosControlViaticos",
                newName: "IX_CircuitosControlViaticos_UnidadId");

            migrationBuilder.RenameIndex(
                name: "IX_CircuitosControlViaticos_SafPagadorId",
                table: "CircuitosControlViaticos",
                newName: "IX_CircuitosControlViaticos_PagadorId");

            migrationBuilder.RenameIndex(
                name: "IX_CircuitosControlViaticos_SafOrigenId",
                table: "CircuitosControlViaticos",
                newName: "IX_CircuitosControlViaticos_ContralorId");

            migrationBuilder.AddForeignKey(
                name: "FK_CircuitosControlViaticos_Unidades_ContralorId",
                table: "CircuitosControlViaticos",
                column: "ContralorId",
                principalTable: "Unidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CircuitosControlViaticos_SAF_PagadorId",
                table: "CircuitosControlViaticos",
                column: "PagadorId",
                principalTable: "SAF",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CircuitosControlViaticos_Unidades_UnidadId",
                table: "CircuitosControlViaticos",
                column: "UnidadId",
                principalTable: "Unidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
