using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig401 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeZonaEspecifico",
                table: "Personas",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "TipoSituacionEspecialId",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ValorControlConceptos",
                table: "EscalasCabecera",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "TiposSituacionesEspeciales",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposSituacionesEspeciales", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Personas_TipoSituacionEspecialId",
                table: "Personas",
                column: "TipoSituacionEspecialId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_TiposSituacionesEspeciales_TipoSituacionEspecialId",
                table: "Personas",
                column: "TipoSituacionEspecialId",
                principalTable: "TiposSituacionesEspeciales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_TiposSituacionesEspeciales_TipoSituacionEspecialId",
                table: "Personas");

            migrationBuilder.DropTable(
                name: "TiposSituacionesEspeciales");

            migrationBuilder.DropIndex(
                name: "IX_Personas_TipoSituacionEspecialId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "PorcentajeZonaEspecifico",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "TipoSituacionEspecialId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "ValorControlConceptos",
                table: "EscalasCabecera");
        }
    }
}
