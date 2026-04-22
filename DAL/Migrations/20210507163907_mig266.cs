using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig266 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "SubCodigo",
                table: "ConceptosHaberes",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DescuentoAFIP",
                table: "ConceptosHaberes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ReintegroAFIP",
                table: "ConceptosHaberes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesMensuales_Periodo",
                table: "LiquidacionesMensuales",
                column: "Periodo");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_Codigo",
                table: "ConceptosHaberes",
                column: "Codigo");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_DescuentoAFIP",
                table: "ConceptosHaberes",
                column: "DescuentoAFIP");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_ReintegroAFIP",
                table: "ConceptosHaberes",
                column: "ReintegroAFIP");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosHaberes_SubCodigo",
                table: "ConceptosHaberes",
                column: "SubCodigo");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesMensuales_Periodo",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_Codigo",
                table: "ConceptosHaberes");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_DescuentoAFIP",
                table: "ConceptosHaberes");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_ReintegroAFIP",
                table: "ConceptosHaberes");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosHaberes_SubCodigo",
                table: "ConceptosHaberes");

            migrationBuilder.DropColumn(
                name: "DescuentoAFIP",
                table: "ConceptosHaberes");

            migrationBuilder.DropColumn(
                name: "ReintegroAFIP",
                table: "ConceptosHaberes");

            migrationBuilder.AlterColumn<string>(
                name: "SubCodigo",
                table: "ConceptosHaberes",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
