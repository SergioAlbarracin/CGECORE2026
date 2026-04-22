using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig545 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ColoresEventosCalendario_Modulos_ModuloId",
                table: "ColoresEventosCalendario");

            migrationBuilder.DropIndex(
                name: "IX_ColoresEventosCalendario_ModuloId",
                table: "ColoresEventosCalendario");

            migrationBuilder.DropColumn(
                name: "ModuloId",
                table: "ColoresEventosCalendario");

            migrationBuilder.AddColumn<int>(
                name: "ModuloId",
                table: "EventosCalendario",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EventosCalendario_ModuloId",
                table: "EventosCalendario",
                column: "ModuloId");

            migrationBuilder.AddForeignKey(
                name: "FK_EventosCalendario_Modulos_ModuloId",
                table: "EventosCalendario",
                column: "ModuloId",
                principalTable: "Modulos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EventosCalendario_Modulos_ModuloId",
                table: "EventosCalendario");

            migrationBuilder.DropIndex(
                name: "IX_EventosCalendario_ModuloId",
                table: "EventosCalendario");

            migrationBuilder.DropColumn(
                name: "ModuloId",
                table: "EventosCalendario");

            migrationBuilder.AddColumn<int>(
                name: "ModuloId",
                table: "ColoresEventosCalendario",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ColoresEventosCalendario_ModuloId",
                table: "ColoresEventosCalendario",
                column: "ModuloId");

            migrationBuilder.AddForeignKey(
                name: "FK_ColoresEventosCalendario_Modulos_ModuloId",
                table: "ColoresEventosCalendario",
                column: "ModuloId",
                principalTable: "Modulos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
