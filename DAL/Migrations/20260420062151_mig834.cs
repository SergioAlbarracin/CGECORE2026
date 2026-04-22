using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig834 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EquipoId",
                table: "DocumentosValidacion",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EquiposValidacion",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    Baja = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquiposValidacion", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosValidacion_EquipoId",
                table: "DocumentosValidacion",
                column: "EquipoId");

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentosValidacion_EquiposValidacion_EquipoId",
                table: "DocumentosValidacion",
                column: "EquipoId",
                principalTable: "EquiposValidacion",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DocumentosValidacion_EquiposValidacion_EquipoId",
                table: "DocumentosValidacion");

            migrationBuilder.DropTable(
                name: "EquiposValidacion");

            migrationBuilder.DropIndex(
                name: "IX_DocumentosValidacion_EquipoId",
                table: "DocumentosValidacion");

            migrationBuilder.DropColumn(
                name: "EquipoId",
                table: "DocumentosValidacion");
        }
    }
}
