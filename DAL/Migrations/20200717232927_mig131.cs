using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig131 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DatosBNA",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Calle = table.Column<string>(nullable: true),
                    Sigla = table.Column<string>(nullable: true),
                    Numero = table.Column<string>(nullable: true),
                    CodigoPostal = table.Column<string>(nullable: true),
                    Localidad = table.Column<string>(nullable: true),
                    Provincia = table.Column<string>(nullable: true),
                    CUIT = table.Column<string>(nullable: true),
                    telefono = table.Column<string>(nullable: true),
                    FAX = table.Column<string>(nullable: true),
                    Sucursal = table.Column<string>(nullable: true),
                    CBU = table.Column<string>(nullable: true),
                    Convenio = table.Column<string>(nullable: true),
                    Entidad = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DatosBNA", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EnviosBNA",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Denominacion = table.Column<string>(nullable: true),
                    FechaCompensacion = table.Column<DateTime>(nullable: false),
                    Binario = table.Column<byte[]>(nullable: true),
                    LiquidacionId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnviosBNA", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnviosBNA_LiquidacionesMensuales_LiquidacionId",
                        column: x => x.LiquidacionId,
                        principalTable: "LiquidacionesMensuales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EnviosBNA_LiquidacionId",
                table: "EnviosBNA",
                column: "LiquidacionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DatosBNA");

            migrationBuilder.DropTable(
                name: "EnviosBNA");
        }
    }
}
