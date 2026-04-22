using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig357 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TiposContrataciones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposContrataciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposOrdenesCompra",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposOrdenesCompra", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ActosContractuales",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    SAFId = table.Column<int>(nullable: true),
                    FechaAdjudicacion = table.Column<DateTime>(nullable: false),
                    Objeto = table.Column<string>(nullable: true),
                    TipoContratacionId = table.Column<int>(nullable: true),
                    Numero = table.Column<int>(nullable: false),
                    Ejercicio = table.Column<int>(nullable: false),
                    BAPIN = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActosContractuales", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActosContractuales_SAF_SAFId",
                        column: x => x.SAFId,
                        principalTable: "SAF",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ActosContractuales_TiposContrataciones_TipoContratacionId",
                        column: x => x.TipoContratacionId,
                        principalTable: "TiposContrataciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrdenesCompraCabecera",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ProveedorId = table.Column<int>(nullable: true),
                    Numero = table.Column<int>(nullable: false),
                    Ejercicio = table.Column<int>(nullable: false),
                    Importe = table.Column<decimal>(nullable: false),
                    ActoContractualId = table.Column<int>(nullable: true),
                    SAFId = table.Column<int>(nullable: true),
                    TipoOrdenCompraId = table.Column<int>(nullable: true),
                    Fecha = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesCompraCabecera", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdenesCompraCabecera_ActosContractuales_ActoContractualId",
                        column: x => x.ActoContractualId,
                        principalTable: "ActosContractuales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesCompraCabecera_Proveedores_ProveedorId",
                        column: x => x.ProveedorId,
                        principalTable: "Proveedores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesCompraCabecera_SAF_SAFId",
                        column: x => x.SAFId,
                        principalTable: "SAF",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesCompraCabecera_TiposOrdenesCompra_TipoOrdenCompraId",
                        column: x => x.TipoOrdenCompraId,
                        principalTable: "TiposOrdenesCompra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ActosContractuales_SAFId",
                table: "ActosContractuales",
                column: "SAFId");

            migrationBuilder.CreateIndex(
                name: "IX_ActosContractuales_TipoContratacionId",
                table: "ActosContractuales",
                column: "TipoContratacionId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesCompraCabecera_ActoContractualId",
                table: "OrdenesCompraCabecera",
                column: "ActoContractualId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesCompraCabecera_ProveedorId",
                table: "OrdenesCompraCabecera",
                column: "ProveedorId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesCompraCabecera_SAFId",
                table: "OrdenesCompraCabecera",
                column: "SAFId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesCompraCabecera_TipoOrdenCompraId",
                table: "OrdenesCompraCabecera",
                column: "TipoOrdenCompraId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrdenesCompraCabecera");

            migrationBuilder.DropTable(
                name: "ActosContractuales");

            migrationBuilder.DropTable(
                name: "TiposOrdenesCompra");

            migrationBuilder.DropTable(
                name: "TiposContrataciones");
        }
    }
}
