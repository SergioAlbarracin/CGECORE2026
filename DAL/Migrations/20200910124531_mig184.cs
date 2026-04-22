using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig184 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DependenciaId",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DependenciaId",
                table: "LiquidacionesPersonas",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DependenciasULH",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ULHId = table.Column<int>(nullable: true),
                    Nombre = table.Column<string>(nullable: true),
                    FechaBaja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DependenciasULH", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DependenciasULH_ULH_ULHId",
                        column: x => x.ULHId,
                        principalTable: "ULH",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Personas_DependenciaId",
                table: "Personas",
                column: "DependenciaId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesPersonas_DependenciaId",
                table: "LiquidacionesPersonas",
                column: "DependenciaId");

            migrationBuilder.CreateIndex(
                name: "IX_DependenciasULH_ULHId",
                table: "DependenciasULH",
                column: "ULHId");

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesPersonas_DependenciasULH_DependenciaId",
                table: "LiquidacionesPersonas",
                column: "DependenciaId",
                principalTable: "DependenciasULH",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_DependenciasULH_DependenciaId",
                table: "Personas",
                column: "DependenciaId",
                principalTable: "DependenciasULH",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesPersonas_DependenciasULH_DependenciaId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropForeignKey(
                name: "FK_Personas_DependenciasULH_DependenciaId",
                table: "Personas");

            migrationBuilder.DropTable(
                name: "DependenciasULH");

            migrationBuilder.DropIndex(
                name: "IX_Personas_DependenciaId",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesPersonas_DependenciaId",
                table: "LiquidacionesPersonas");

            migrationBuilder.DropColumn(
                name: "DependenciaId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "DependenciaId",
                table: "LiquidacionesPersonas");
        }
    }
}
