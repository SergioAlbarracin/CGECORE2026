using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig561 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SubcuentaCasinoId",
                table: "DescuentosMensualesRenglones",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SubCuentasCasinos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Codigo = table.Column<int>(nullable: false),
                    Nombre = table.Column<string>(nullable: true),
                    Casino = table.Column<bool>(nullable: false),
                    BBMM = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubCuentasCasinos", x => x.Id);
                });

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DescuentosMensualesRenglones_SubCuentasCasinos_SubcuentaCasinoId",
                table: "DescuentosMensualesRenglones");

            migrationBuilder.DropTable(
                name: "SubCuentasCasinos");

            migrationBuilder.DropIndex(
                name: "IX_DescuentosMensualesRenglones_SubcuentaCasinoId",
                table: "DescuentosMensualesRenglones");

            migrationBuilder.DropColumn(
                name: "SubcuentaCasinoId",
                table: "DescuentosMensualesRenglones");
        }
    }
}
