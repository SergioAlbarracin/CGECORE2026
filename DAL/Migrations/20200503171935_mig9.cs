using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig9 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CertificacionesGanancias",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    PersonaId = table.Column<long>(nullable: true),
                    LegajoId = table.Column<int>(nullable: false),
                    LiquidacionId = table.Column<int>(nullable: false),
                    Haberes = table.Column<decimal>(nullable: false),
                    Aportes = table.Column<decimal>(nullable: false),
                    Seguros = table.Column<decimal>(nullable: false),
                    ObraSocial = table.Column<decimal>(nullable: false),
                    DeduccionEspecial = table.Column<decimal>(nullable: false),
                    Pagado = table.Column<decimal>(nullable: false),
                    Donaciones = table.Column<decimal>(nullable: false),
                    Reintegrado = table.Column<decimal>(nullable: false),
                    Intereses = table.Column<decimal>(nullable: false),
                    OtrasDeducciones = table.Column<decimal>(nullable: false),
                    MedicinaPrepaga = table.Column<decimal>(nullable: false),
                    ServicioDomestico = table.Column<decimal>(nullable: false),
                    Viaticos = table.Column<decimal>(nullable: false),
                    GastosSepelio = table.Column<decimal>(nullable: false),
                    HonorariosMedicos = table.Column<decimal>(nullable: false),
                    RemuneracionesOtrosEmpleos = table.Column<decimal>(nullable: false),
                    ObraSocialOtrosEmpleos = table.Column<decimal>(nullable: false),
                    AportesOtrosEmpleos = table.Column<decimal>(nullable: false),
                    ImpuestoDeterminado = table.Column<decimal>(nullable: false),
                    Subtotal = table.Column<decimal>(nullable: false),
                    APagar = table.Column<decimal>(nullable: false),
                    AReintegrar = table.Column<decimal>(nullable: false),
                    DeduccionEspecifica = table.Column<decimal>(nullable: false),
                    Esposa = table.Column<decimal>(nullable: false),
                    GananciaNeta = table.Column<decimal>(nullable: false),
                    GananciaNetaSobreExcedente = table.Column<decimal>(nullable: false),
                    GananciaNetaSujetaImpuesto = table.Column<decimal>(nullable: false),
                    GananciaNoImponible = table.Column<decimal>(nullable: false),
                    Hijos = table.Column<decimal>(nullable: false),
                    TotalDeducciones = table.Column<decimal>(nullable: false),
                    ValorEscala = table.Column<decimal>(nullable: false),
                    TotalDeduccionesEspeciales = table.Column<decimal>(nullable: false),
                    Ejercicio = table.Column<decimal>(nullable: false),
                    PagoACuenta = table.Column<decimal>(nullable: false),
                    SAC1 = table.Column<decimal>(nullable: false),
                    RemuneracionComputable = table.Column<decimal>(nullable: false),
                    ProrrateoSAC = table.Column<decimal>(nullable: false),
                    SindicatoOtrosEmpleos = table.Column<decimal>(nullable: false),
                    Alquileres = table.Column<decimal>(nullable: false),
                    RetencionesOtrosEmpleos = table.Column<decimal>(nullable: false),
                    Adescontar = table.Column<decimal>(nullable: false),
                    Sindicato = table.Column<decimal>(nullable: false),
                    RetribucionesNoHabituales = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CertificacionesGanancias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CertificacionesGanancias_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CertificacionesGanancias_PersonaId",
                table: "CertificacionesGanancias",
                column: "PersonaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CertificacionesGanancias");
        }
    }
}
