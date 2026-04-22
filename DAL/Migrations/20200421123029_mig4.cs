using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig4 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaAprobadoEntidad",
                table: "Prestamos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EntidadId",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "OpcionesPrestamos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    PrestamoId = table.Column<int>(nullable: true),
                    ImportePrestado = table.Column<decimal>(nullable: false),
                    ImporteCuota = table.Column<decimal>(nullable: false),
                    CantidadCuotas = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpcionesPrestamos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OpcionesPrestamos_Prestamos_PrestamoId",
                        column: x => x.PrestamoId,
                        principalTable: "Prestamos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Personas_EntidadId",
                table: "Personas",
                column: "EntidadId");

            migrationBuilder.CreateIndex(
                name: "IX_OpcionesPrestamos_PrestamoId",
                table: "OpcionesPrestamos",
                column: "PrestamoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_Entidades_EntidadId",
                table: "Personas",
                column: "EntidadId",
                principalTable: "Entidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_Entidades_EntidadId",
                table: "Personas");

            migrationBuilder.DropTable(
                name: "OpcionesPrestamos");

            migrationBuilder.DropIndex(
                name: "IX_Personas_EntidadId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "FechaAprobadoEntidad",
                table: "Prestamos");

            migrationBuilder.DropColumn(
                name: "EntidadId",
                table: "Personas");
        }
    }
}
