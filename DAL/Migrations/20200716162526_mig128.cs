using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig128 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ElevacionCGEViaticos_SAF_SAFId",
                table: "ElevacionCGEViaticos");

            migrationBuilder.DropForeignKey(
                name: "FK_RendicionViaticos_SAF_SAFId",
                table: "RendicionViaticos");

            migrationBuilder.RenameColumn(
                name: "SAFId",
                table: "RendicionViaticos",
                newName: "CircuitoId");

            migrationBuilder.RenameIndex(
                name: "IX_RendicionViaticos_SAFId",
                table: "RendicionViaticos",
                newName: "IX_RendicionViaticos_CircuitoId");

            migrationBuilder.RenameColumn(
                name: "SAFId",
                table: "ElevacionCGEViaticos",
                newName: "CircuitoId");

            migrationBuilder.RenameIndex(
                name: "IX_ElevacionCGEViaticos_SAFId",
                table: "ElevacionCGEViaticos",
                newName: "IX_ElevacionCGEViaticos_CircuitoId");

            migrationBuilder.AddColumn<DateTime>(
                name: "Anulacion",
                table: "RendicionViaticos",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Aprobacion",
                table: "RendicionViaticos",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ProcesadoCGE",
                table: "RendicionViaticos",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UsuarioAnuladorId",
                table: "RendicionViaticos",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Binario",
                table: "PreguntasFrecuentes",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RendicionViaticos_UsuarioAnuladorId",
                table: "RendicionViaticos",
                column: "UsuarioAnuladorId");

            migrationBuilder.AddForeignKey(
                name: "FK_ElevacionCGEViaticos_CircuitosControlViaticos_CircuitoId",
                table: "ElevacionCGEViaticos",
                column: "CircuitoId",
                principalTable: "CircuitosControlViaticos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RendicionViaticos_CircuitosControlViaticos_CircuitoId",
                table: "RendicionViaticos",
                column: "CircuitoId",
                principalTable: "CircuitosControlViaticos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RendicionViaticos_Personas_UsuarioAnuladorId",
                table: "RendicionViaticos",
                column: "UsuarioAnuladorId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ElevacionCGEViaticos_CircuitosControlViaticos_CircuitoId",
                table: "ElevacionCGEViaticos");

            migrationBuilder.DropForeignKey(
                name: "FK_RendicionViaticos_CircuitosControlViaticos_CircuitoId",
                table: "RendicionViaticos");

            migrationBuilder.DropForeignKey(
                name: "FK_RendicionViaticos_Personas_UsuarioAnuladorId",
                table: "RendicionViaticos");

            migrationBuilder.DropIndex(
                name: "IX_RendicionViaticos_UsuarioAnuladorId",
                table: "RendicionViaticos");

            migrationBuilder.DropColumn(
                name: "Anulacion",
                table: "RendicionViaticos");

            migrationBuilder.DropColumn(
                name: "Aprobacion",
                table: "RendicionViaticos");

            migrationBuilder.DropColumn(
                name: "ProcesadoCGE",
                table: "RendicionViaticos");

            migrationBuilder.DropColumn(
                name: "UsuarioAnuladorId",
                table: "RendicionViaticos");

            migrationBuilder.DropColumn(
                name: "Binario",
                table: "PreguntasFrecuentes");

            migrationBuilder.RenameColumn(
                name: "CircuitoId",
                table: "RendicionViaticos",
                newName: "SAFId");

            migrationBuilder.RenameIndex(
                name: "IX_RendicionViaticos_CircuitoId",
                table: "RendicionViaticos",
                newName: "IX_RendicionViaticos_SAFId");

            migrationBuilder.RenameColumn(
                name: "CircuitoId",
                table: "ElevacionCGEViaticos",
                newName: "SAFId");

            migrationBuilder.RenameIndex(
                name: "IX_ElevacionCGEViaticos_CircuitoId",
                table: "ElevacionCGEViaticos",
                newName: "IX_ElevacionCGEViaticos_SAFId");

            migrationBuilder.AddForeignKey(
                name: "FK_ElevacionCGEViaticos_SAF_SAFId",
                table: "ElevacionCGEViaticos",
                column: "SAFId",
                principalTable: "SAF",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RendicionViaticos_SAF_SAFId",
                table: "RendicionViaticos",
                column: "SAFId",
                principalTable: "SAF",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
