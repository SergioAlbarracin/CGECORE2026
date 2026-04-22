using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig105 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UnidadId",
                table: "RendicionViaticos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RendicionViaticos_UnidadId",
                table: "RendicionViaticos",
                column: "UnidadId");

            migrationBuilder.AddForeignKey(
                name: "FK_RendicionViaticos_Unidades_UnidadId",
                table: "RendicionViaticos",
                column: "UnidadId",
                principalTable: "Unidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RendicionViaticos_Unidades_UnidadId",
                table: "RendicionViaticos");

            migrationBuilder.DropIndex(
                name: "IX_RendicionViaticos_UnidadId",
                table: "RendicionViaticos");

            migrationBuilder.DropColumn(
                name: "UnidadId",
                table: "RendicionViaticos");
        }
    }
}
