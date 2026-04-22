using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig342 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "CompletaOPPersonaId",
                table: "ElevacionCGEViaticos",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "EnviaEquipoBancoPersonaId",
                table: "ElevacionCGEViaticos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ElevacionCGEViaticos_CompletaOPPersonaId",
                table: "ElevacionCGEViaticos",
                column: "CompletaOPPersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_ElevacionCGEViaticos_EnviaEquipoBancoPersonaId",
                table: "ElevacionCGEViaticos",
                column: "EnviaEquipoBancoPersonaId");

            migrationBuilder.AddForeignKey(
                name: "FK_ElevacionCGEViaticos_Personas_CompletaOPPersonaId",
                table: "ElevacionCGEViaticos",
                column: "CompletaOPPersonaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ElevacionCGEViaticos_Personas_EnviaEquipoBancoPersonaId",
                table: "ElevacionCGEViaticos",
                column: "EnviaEquipoBancoPersonaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ElevacionCGEViaticos_Personas_CompletaOPPersonaId",
                table: "ElevacionCGEViaticos");

            migrationBuilder.DropForeignKey(
                name: "FK_ElevacionCGEViaticos_Personas_EnviaEquipoBancoPersonaId",
                table: "ElevacionCGEViaticos");

            migrationBuilder.DropIndex(
                name: "IX_ElevacionCGEViaticos_CompletaOPPersonaId",
                table: "ElevacionCGEViaticos");

            migrationBuilder.DropIndex(
                name: "IX_ElevacionCGEViaticos_EnviaEquipoBancoPersonaId",
                table: "ElevacionCGEViaticos");

            migrationBuilder.DropColumn(
                name: "CompletaOPPersonaId",
                table: "ElevacionCGEViaticos");

            migrationBuilder.DropColumn(
                name: "EnviaEquipoBancoPersonaId",
                table: "ElevacionCGEViaticos");
        }
    }
}
