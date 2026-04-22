using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig523 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DevolverEmbargo",
                table: "LiquidacionesRenglones",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "LiquidacionRenglonId",
                table: "EnviosBNARenglones",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnviosBNARenglones_LiquidacionRenglonId",
                table: "EnviosBNARenglones",
                column: "LiquidacionRenglonId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnviosBNARenglones_LiquidacionesRenglones_LiquidacionRenglonId",
                table: "EnviosBNARenglones",
                column: "LiquidacionRenglonId",
                principalTable: "LiquidacionesRenglones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnviosBNARenglones_LiquidacionesRenglones_LiquidacionRenglonId",
                table: "EnviosBNARenglones");

            migrationBuilder.DropIndex(
                name: "IX_EnviosBNARenglones_LiquidacionRenglonId",
                table: "EnviosBNARenglones");

            migrationBuilder.DropColumn(
                name: "DevolverEmbargo",
                table: "LiquidacionesRenglones");

            migrationBuilder.DropColumn(
                name: "LiquidacionRenglonId",
                table: "EnviosBNARenglones");
        }
    }
}
