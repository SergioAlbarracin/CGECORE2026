using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig181 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IngresoCabeceraId",
                table: "IngresosRenglones",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumeroRenglon",
                table: "IngresosRenglones",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "Confirmacion",
                table: "Ingresos",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TipoDocumentoIngreso",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoDocumentoIngreso", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IngresosDocumentos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    IngresoCabeceraId = table.Column<int>(nullable: true),
                    TokenDocumento = table.Column<string>(nullable: true),
                    Descripcion = table.Column<string>(nullable: true),
                    NombreArchivo = table.Column<string>(nullable: true),
                    Binario = table.Column<byte[]>(nullable: true),
                    TipoId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IngresosDocumentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IngresosDocumentos_Ingresos_IngresoCabeceraId",
                        column: x => x.IngresoCabeceraId,
                        principalTable: "Ingresos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IngresosDocumentos_TipoDocumentoIngreso_TipoId",
                        column: x => x.TipoId,
                        principalTable: "TipoDocumentoIngreso",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IngresosRenglones_IngresoCabeceraId",
                table: "IngresosRenglones",
                column: "IngresoCabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_IngresosDocumentos_IngresoCabeceraId",
                table: "IngresosDocumentos",
                column: "IngresoCabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_IngresosDocumentos_TipoId",
                table: "IngresosDocumentos",
                column: "TipoId");

            migrationBuilder.AddForeignKey(
                name: "FK_IngresosRenglones_Ingresos_IngresoCabeceraId",
                table: "IngresosRenglones",
                column: "IngresoCabeceraId",
                principalTable: "Ingresos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IngresosRenglones_Ingresos_IngresoCabeceraId",
                table: "IngresosRenglones");

            migrationBuilder.DropTable(
                name: "IngresosDocumentos");

            migrationBuilder.DropTable(
                name: "TipoDocumentoIngreso");

            migrationBuilder.DropIndex(
                name: "IX_IngresosRenglones_IngresoCabeceraId",
                table: "IngresosRenglones");

            migrationBuilder.DropColumn(
                name: "IngresoCabeceraId",
                table: "IngresosRenglones");

            migrationBuilder.DropColumn(
                name: "NumeroRenglon",
                table: "IngresosRenglones");

            migrationBuilder.DropColumn(
                name: "Confirmacion",
                table: "Ingresos");
        }
    }
}
