using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig826 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipoLiquidacionId",
                table: "RendicionViaticos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RendicionViaticos_TipoLiquidacionId",
                table: "RendicionViaticos",
                column: "TipoLiquidacionId");

            migrationBuilder.AddForeignKey(
                name: "FK_RendicionViaticos_TiposLiquidacionesViaticos_TipoLiquidacionId",
                table: "RendicionViaticos",
                column: "TipoLiquidacionId",
                principalTable: "TiposLiquidacionesViaticos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RendicionViaticos_TiposLiquidacionesViaticos_TipoLiquidacionId",
                table: "RendicionViaticos");

            migrationBuilder.DropIndex(
                name: "IX_RendicionViaticos_TipoLiquidacionId",
                table: "RendicionViaticos");

            migrationBuilder.DropColumn(
                name: "TipoLiquidacionId",
                table: "RendicionViaticos");
        }
    }
}
