using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig232 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_escalasAntiguedadDocentes",
                table: "escalasAntiguedadDocentes");

            migrationBuilder.RenameTable(
                name: "escalasAntiguedadDocentes",
                newName: "EscalasAntiguedadDocentes");

            migrationBuilder.AddColumn<int>(
                name: "DescuentoRenglonId",
                table: "LiquidacionesRenglones",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ValorSMVM",
                table: "EscalasCabecera",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "ConceptoHaberId",
                table: "ConceptosDescuentos",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_EscalasAntiguedadDocentes",
                table: "EscalasAntiguedadDocentes",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesRenglones_DescuentoRenglonId",
                table: "LiquidacionesRenglones",
                column: "DescuentoRenglonId");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosDescuentos_ConceptoHaberId",
                table: "ConceptosDescuentos",
                column: "ConceptoHaberId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConceptosDescuentos_ConceptosHaberes_ConceptoHaberId",
                table: "ConceptosDescuentos",
                column: "ConceptoHaberId",
                principalTable: "ConceptosHaberes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesRenglones_DescuentosMensualesRenglones_DescuentoRenglonId",
                table: "LiquidacionesRenglones",
                column: "DescuentoRenglonId",
                principalTable: "DescuentosMensualesRenglones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConceptosDescuentos_ConceptosHaberes_ConceptoHaberId",
                table: "ConceptosDescuentos");

            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesRenglones_DescuentosMensualesRenglones_DescuentoRenglonId",
                table: "LiquidacionesRenglones");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesRenglones_DescuentoRenglonId",
                table: "LiquidacionesRenglones");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EscalasAntiguedadDocentes",
                table: "EscalasAntiguedadDocentes");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosDescuentos_ConceptoHaberId",
                table: "ConceptosDescuentos");

            migrationBuilder.DropColumn(
                name: "DescuentoRenglonId",
                table: "LiquidacionesRenglones");

            migrationBuilder.DropColumn(
                name: "ValorSMVM",
                table: "EscalasCabecera");

            migrationBuilder.DropColumn(
                name: "ConceptoHaberId",
                table: "ConceptosDescuentos");

            migrationBuilder.RenameTable(
                name: "EscalasAntiguedadDocentes",
                newName: "escalasAntiguedadDocentes");

            migrationBuilder.AddPrimaryKey(
                name: "PK_escalasAntiguedadDocentes",
                table: "escalasAntiguedadDocentes",
                column: "Id");
        }
    }
}
