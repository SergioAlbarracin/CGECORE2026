using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig26 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RegionId",
                table: "ViaticosCabecera",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SAFId",
                table: "ViaticosCabecera",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TipoPagoId",
                table: "ViaticosCabecera",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UnidadId",
                table: "ViaticosCabecera",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SAFId",
                table: "Unidades",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SAF",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Codigo = table.Column<string>(nullable: true),
                    Abreviatura = table.Column<string>(nullable: true),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SAF", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ViaticosCabecera_RegionId",
                table: "ViaticosCabecera",
                column: "RegionId");

            migrationBuilder.CreateIndex(
                name: "IX_ViaticosCabecera_SAFId",
                table: "ViaticosCabecera",
                column: "SAFId");

            migrationBuilder.CreateIndex(
                name: "IX_ViaticosCabecera_TipoPagoId",
                table: "ViaticosCabecera",
                column: "TipoPagoId");

            migrationBuilder.CreateIndex(
                name: "IX_ViaticosCabecera_UnidadId",
                table: "ViaticosCabecera",
                column: "UnidadId");

            migrationBuilder.CreateIndex(
                name: "IX_Unidades_SAFId",
                table: "Unidades",
                column: "SAFId");

            migrationBuilder.AddForeignKey(
                name: "FK_Unidades_SAF_SAFId",
                table: "Unidades",
                column: "SAFId",
                principalTable: "SAF",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ViaticosCabecera_Destinos_RegionId",
                table: "ViaticosCabecera",
                column: "RegionId",
                principalTable: "Destinos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ViaticosCabecera_SAF_SAFId",
                table: "ViaticosCabecera",
                column: "SAFId",
                principalTable: "SAF",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ViaticosCabecera_TiposPagos_TipoPagoId",
                table: "ViaticosCabecera",
                column: "TipoPagoId",
                principalTable: "TiposPagos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ViaticosCabecera_Unidades_UnidadId",
                table: "ViaticosCabecera",
                column: "UnidadId",
                principalTable: "Unidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Unidades_SAF_SAFId",
                table: "Unidades");

            migrationBuilder.DropForeignKey(
                name: "FK_ViaticosCabecera_Destinos_RegionId",
                table: "ViaticosCabecera");

            migrationBuilder.DropForeignKey(
                name: "FK_ViaticosCabecera_SAF_SAFId",
                table: "ViaticosCabecera");

            migrationBuilder.DropForeignKey(
                name: "FK_ViaticosCabecera_TiposPagos_TipoPagoId",
                table: "ViaticosCabecera");

            migrationBuilder.DropForeignKey(
                name: "FK_ViaticosCabecera_Unidades_UnidadId",
                table: "ViaticosCabecera");

            migrationBuilder.DropTable(
                name: "SAF");

            migrationBuilder.DropIndex(
                name: "IX_ViaticosCabecera_RegionId",
                table: "ViaticosCabecera");

            migrationBuilder.DropIndex(
                name: "IX_ViaticosCabecera_SAFId",
                table: "ViaticosCabecera");

            migrationBuilder.DropIndex(
                name: "IX_ViaticosCabecera_TipoPagoId",
                table: "ViaticosCabecera");

            migrationBuilder.DropIndex(
                name: "IX_ViaticosCabecera_UnidadId",
                table: "ViaticosCabecera");

            migrationBuilder.DropIndex(
                name: "IX_Unidades_SAFId",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "RegionId",
                table: "ViaticosCabecera");

            migrationBuilder.DropColumn(
                name: "SAFId",
                table: "ViaticosCabecera");

            migrationBuilder.DropColumn(
                name: "TipoPagoId",
                table: "ViaticosCabecera");

            migrationBuilder.DropColumn(
                name: "UnidadId",
                table: "ViaticosCabecera");

            migrationBuilder.DropColumn(
                name: "SAFId",
                table: "Unidades");
        }
    }
}
