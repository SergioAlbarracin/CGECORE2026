using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig572 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesFamiliaresCCD_CertificadEfectivizacionTrasladoPersonas_CabeceraId",
                table: "LiquidacionesFamiliaresCCD");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesFamiliaresCCD_CabeceraId",
                table: "LiquidacionesFamiliaresCCD");

            migrationBuilder.DropColumn(
                name: "CabeceraId",
                table: "LiquidacionesFamiliaresCCD");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CabeceraId",
                table: "LiquidacionesFamiliaresCCD",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesFamiliaresCCD_CabeceraId",
                table: "LiquidacionesFamiliaresCCD",
                column: "CabeceraId");

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesFamiliaresCCD_CertificadEfectivizacionTrasladoPersonas_CabeceraId",
                table: "LiquidacionesFamiliaresCCD",
                column: "CabeceraId",
                principalTable: "CertificadEfectivizacionTrasladoPersonas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
