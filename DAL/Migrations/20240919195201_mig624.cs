using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig624 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DestinosSalariosFamiliares",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DestinosSalariosFamiliares", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DestinosSalariosFamiliaresCabecera",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Desde = table.Column<DateTime>(nullable: false),
                    Hasta = table.Column<DateTime>(nullable: false),
                    Descripcion = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DestinosSalariosFamiliaresCabecera", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DestinosSalariosFamiliaresRenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CabeceraId = table.Column<int>(nullable: true),
                    DestinoId = table.Column<int>(nullable: true),
                    Importe = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DestinosSalariosFamiliaresRenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DestinosSalariosFamiliaresRenglones_DestinosSalariosFamiliaresCabecera_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "DestinosSalariosFamiliaresCabecera",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DestinosSalariosFamiliaresRenglones_DestinosSalariosFamiliares_DestinoId",
                        column: x => x.DestinoId,
                        principalTable: "DestinosSalariosFamiliares",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DestinosSalariosFamiliaresRenglones_CabeceraId",
                table: "DestinosSalariosFamiliaresRenglones",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_DestinosSalariosFamiliaresRenglones_DestinoId",
                table: "DestinosSalariosFamiliaresRenglones",
                column: "DestinoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DestinosSalariosFamiliaresRenglones");

            migrationBuilder.DropTable(
                name: "DestinosSalariosFamiliaresCabecera");

            migrationBuilder.DropTable(
                name: "DestinosSalariosFamiliares");
        }
    }
}
