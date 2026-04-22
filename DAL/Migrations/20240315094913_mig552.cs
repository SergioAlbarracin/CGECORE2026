using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig552 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EnvioRenglonId",
                table: "LiquidacionesRenglones",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesRenglones_EnvioRenglonId",
                table: "LiquidacionesRenglones",
                column: "EnvioRenglonId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesRenglones_EnvioRenglonId",
                table: "LiquidacionesRenglones");

            migrationBuilder.DropColumn(
                name: "EnvioRenglonId",
                table: "LiquidacionesRenglones");
        }
    }
}
