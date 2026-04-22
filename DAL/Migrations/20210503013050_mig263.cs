using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig263 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MesesPatagonica",
                table: "PresentacionesGanancias",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "TablaGanancias",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Periodo = table.Column<int>(nullable: false),
                    Desde = table.Column<decimal>(nullable: false),
                    Hasta = table.Column<decimal>(nullable: false),
                    Monto = table.Column<decimal>(nullable: false),
                    Porcentaje = table.Column<decimal>(nullable: false),
                    Excedente = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TablaGanancias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TopesGanancias",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Periodo = table.Column<int>(nullable: false),
                    Seguros = table.Column<decimal>(nullable: false),
                    Sepelios = table.Column<decimal>(nullable: false),
                    InteresesHipotecarios = table.Column<decimal>(nullable: false),
                    PorcentajeIAF = table.Column<decimal>(nullable: false),
                    Donaciones = table.Column<decimal>(nullable: false),
                    GastosMedicos = table.Column<decimal>(nullable: false),
                    PersonalDomestico = table.Column<decimal>(nullable: false),
                    Alquileres = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TopesGanancias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ValoresGanancias",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Desde = table.Column<int>(nullable: false),
                    Hasta = table.Column<int>(nullable: false),
                    GananciaNoImponible = table.Column<decimal>(nullable: false),
                    Esposa = table.Column<decimal>(nullable: false),
                    Hijo = table.Column<decimal>(nullable: false),
                    OtroFamilia = table.Column<decimal>(nullable: false),
                    DeduccionEspecial = table.Column<decimal>(nullable: false),
                    DeduccionEspecifica = table.Column<decimal>(nullable: false),
                    DeduccionPatagonica = table.Column<decimal>(nullable: false),
                    EsposaPatagonica = table.Column<decimal>(nullable: false),
                    HijoPatagonica = table.Column<decimal>(nullable: false),
                    NoImponiblePatagonica = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ValoresGanancias", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CertificacionesGanancias_LiquidacionMensualId",
                table: "CertificacionesGanancias",
                column: "LiquidacionMensualId");

            migrationBuilder.AddForeignKey(
                name: "FK_CertificacionesGanancias_LiquidacionesMensuales_LiquidacionMensualId",
                table: "CertificacionesGanancias",
                column: "LiquidacionMensualId",
                principalTable: "LiquidacionesMensuales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropTable(
                name: "TablaGanancias");

            migrationBuilder.DropTable(
                name: "TopesGanancias");

            migrationBuilder.DropTable(
                name: "ValoresGanancias");

            migrationBuilder.DropColumn(
                name: "MesesPatagonica",
                table: "PresentacionesGanancias");
        }
    }
}
