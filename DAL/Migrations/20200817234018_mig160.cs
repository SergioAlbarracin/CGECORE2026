using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig160 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DiasDeViaje",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DistanciaKm",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "KilometrosExtras",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Cargas",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CategoriaId = table.Column<int>(nullable: true),
                    Porcentaje = table.Column<decimal>(nullable: false),
                    Familia = table.Column<decimal>(nullable: false),
                    Kilometros = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cargas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cargas_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ImporteViajes",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CategoriaId = table.Column<int>(nullable: true),
                    Viaticos = table.Column<decimal>(nullable: false),
                    ViaticosFamilia = table.Column<decimal>(nullable: false),
                    TopeKilometros = table.Column<decimal>(nullable: false),
                    DiasAnteriores = table.Column<int>(nullable: false),
                    DiasPosteriores = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImporteViajes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ImporteViajes_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pasajes",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    KmDesde = table.Column<int>(nullable: false),
                    KmHasta = table.Column<int>(nullable: false),
                    Porcentaje = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pasajes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Traslados",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CategoriaId = table.Column<int>(nullable: true),
                    KmDesde = table.Column<int>(nullable: false),
                    KmHasta = table.Column<int>(nullable: false),
                    Porcentaje = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Traslados", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Traslados_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cargas_CategoriaId",
                table: "Cargas",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_ImporteViajes_CategoriaId",
                table: "ImporteViajes",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Traslados_CategoriaId",
                table: "Traslados",
                column: "CategoriaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cargas");

            migrationBuilder.DropTable(
                name: "ImporteViajes");

            migrationBuilder.DropTable(
                name: "Pasajes");

            migrationBuilder.DropTable(
                name: "Traslados");

            migrationBuilder.DropColumn(
                name: "DiasDeViaje",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "DistanciaKm",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "KilometrosExtras",
                table: "LiquidacionesPersonas");
        }
    }
}
