using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig77 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "SubCodigo",
                table: "ConceptosDescuentos",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosDescuentos_Codigo",
                table: "ConceptosDescuentos",
                column: "Codigo");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosDescuentos_SubCodigo",
                table: "ConceptosDescuentos",
                column: "SubCodigo");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ConceptosDescuentos_Codigo",
                table: "ConceptosDescuentos");

            migrationBuilder.DropIndex(
                name: "IX_ConceptosDescuentos_SubCodigo",
                table: "ConceptosDescuentos");

            migrationBuilder.AlterColumn<string>(
                name: "SubCodigo",
                table: "ConceptosDescuentos",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
