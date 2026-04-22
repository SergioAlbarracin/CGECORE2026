using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig827 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipoId",
                table: "ElevacionCGEViaticos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ElevacionCGEViaticos_TipoId",
                table: "ElevacionCGEViaticos",
                column: "TipoId");

            migrationBuilder.AddForeignKey(
                name: "FK_ElevacionCGEViaticos_TiposLiquidacionesViaticos_TipoId",
                table: "ElevacionCGEViaticos",
                column: "TipoId",
                principalTable: "TiposLiquidacionesViaticos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ElevacionCGEViaticos_TiposLiquidacionesViaticos_TipoId",
                table: "ElevacionCGEViaticos");

            migrationBuilder.DropIndex(
                name: "IX_ElevacionCGEViaticos_TipoId",
                table: "ElevacionCGEViaticos");

            migrationBuilder.DropColumn(
                name: "TipoId",
                table: "ElevacionCGEViaticos");
        }
    }
}
