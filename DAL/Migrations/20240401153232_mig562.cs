using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig562 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DescuentosMensualesRenglones_SubCuentasCasinos_SubcuentaCasinoId",
                table: "DescuentosMensualesRenglones");

            migrationBuilder.DropIndex(
                name: "IX_DescuentosMensualesRenglones_SubcuentaCasinoId",
                table: "DescuentosMensualesRenglones");

            migrationBuilder.DropColumn(
                name: "SubcuentaCasinoId",
                table: "DescuentosMensualesRenglones");

            migrationBuilder.CreateTable(
                name: "DescuentosMensualesRenglonesSubcuentas",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    RenglonId = table.Column<int>(nullable: true),
                    SubcuentaCasinoId = table.Column<int>(nullable: true),
                    Importe = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DescuentosMensualesRenglonesSubcuentas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DescuentosMensualesRenglonesSubcuentas_DescuentosMensualesRenglones_RenglonId",
                        column: x => x.RenglonId,
                        principalTable: "DescuentosMensualesRenglones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DescuentosMensualesRenglonesSubcuentas_SubCuentasCasinos_SubcuentaCasinoId",
                        column: x => x.SubcuentaCasinoId,
                        principalTable: "SubCuentasCasinos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DescuentosMensualesRenglonesSubcuentas_RenglonId",
                table: "DescuentosMensualesRenglonesSubcuentas",
                column: "RenglonId");

            migrationBuilder.CreateIndex(
                name: "IX_DescuentosMensualesRenglonesSubcuentas_SubcuentaCasinoId",
                table: "DescuentosMensualesRenglonesSubcuentas",
                column: "SubcuentaCasinoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DescuentosMensualesRenglonesSubcuentas");

            migrationBuilder.AddColumn<int>(
                name: "SubcuentaCasinoId",
                table: "DescuentosMensualesRenglones",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DescuentosMensualesRenglones_SubcuentaCasinoId",
                table: "DescuentosMensualesRenglones",
                column: "SubcuentaCasinoId");

            migrationBuilder.AddForeignKey(
                name: "FK_DescuentosMensualesRenglones_SubCuentasCasinos_SubcuentaCasinoId",
                table: "DescuentosMensualesRenglones",
                column: "SubcuentaCasinoId",
                principalTable: "SubCuentasCasinos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
