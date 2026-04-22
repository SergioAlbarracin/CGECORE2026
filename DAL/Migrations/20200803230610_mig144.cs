using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig144 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ArmaEspecialidadId",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroObraSocial",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CantidadPersonasCCD",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "NumeroCuentaBNA",
                table: "LiquidacionesPersonas",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumeroRecibo",
                table: "LiquidacionesPersonas",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Observaciones",
                table: "LiquidacionesPersonas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Token",
                table: "LiquidacionesPersonas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TextoRecibo",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EscalafonId",
                table: "Categorias",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumeroFichaSeguro",
                table: "Categorias",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PlantaId",
                table: "Categorias",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ArmasEspecialidades",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Abreviatura = table.Column<string>(nullable: true),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArmasEspecialidades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Escalafones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Escalafones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposPlantas",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposPlantas", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Personas_ArmaEspecialidadId",
                table: "Personas",
                column: "ArmaEspecialidadId");

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_EscalafonId",
                table: "Categorias",
                column: "EscalafonId");

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_PlantaId",
                table: "Categorias",
                column: "PlantaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Categorias_Escalafones_EscalafonId",
                table: "Categorias",
                column: "EscalafonId",
                principalTable: "Escalafones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Categorias_TiposPlantas_PlantaId",
                table: "Categorias",
                column: "PlantaId",
                principalTable: "TiposPlantas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_ArmasEspecialidades_ArmaEspecialidadId",
                table: "Personas",
                column: "ArmaEspecialidadId",
                principalTable: "ArmasEspecialidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Categorias_Escalafones_EscalafonId",
                table: "Categorias");

            migrationBuilder.DropForeignKey(
                name: "FK_Categorias_TiposPlantas_PlantaId",
                table: "Categorias");

            migrationBuilder.DropForeignKey(
                name: "FK_Personas_ArmasEspecialidades_ArmaEspecialidadId",
                table: "Personas");

            migrationBuilder.DropTable(
                name: "ArmasEspecialidades");

            migrationBuilder.DropTable(
                name: "Escalafones");

            migrationBuilder.DropTable(
                name: "TiposPlantas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_ArmaEspecialidadId",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Categorias_EscalafonId",
                table: "Categorias");

            migrationBuilder.DropIndex(
                name: "IX_Categorias_PlantaId",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "ArmaEspecialidadId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "NumeroObraSocial",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "CantidadPersonasCCD",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "NumeroCuentaBNA",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "NumeroRecibo",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "Observaciones",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "Token",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "TextoRecibo",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "EscalafonId",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "NumeroFichaSeguro",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "PlantaId",
                table: "Categorias");
        }
    }
}
