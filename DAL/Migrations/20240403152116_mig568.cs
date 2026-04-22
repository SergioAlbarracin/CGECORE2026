using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig568 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "UsuarioAltaId",
                table: "PersonasEmbargos",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UsuarioBajaId",
                table: "PersonasEmbargos",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UsuarioModificaId",
                table: "PersonasEmbargos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEmbargos_UsuarioAltaId",
                table: "PersonasEmbargos",
                column: "UsuarioAltaId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEmbargos_UsuarioBajaId",
                table: "PersonasEmbargos",
                column: "UsuarioBajaId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasEmbargos_UsuarioModificaId",
                table: "PersonasEmbargos",
                column: "UsuarioModificaId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasEmbargos_Personas_UsuarioAltaId",
                table: "PersonasEmbargos",
                column: "UsuarioAltaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasEmbargos_Personas_UsuarioBajaId",
                table: "PersonasEmbargos",
                column: "UsuarioBajaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasEmbargos_Personas_UsuarioModificaId",
                table: "PersonasEmbargos",
                column: "UsuarioModificaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasEmbargos_Personas_UsuarioAltaId",
                table: "PersonasEmbargos");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonasEmbargos_Personas_UsuarioBajaId",
                table: "PersonasEmbargos");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonasEmbargos_Personas_UsuarioModificaId",
                table: "PersonasEmbargos");

            migrationBuilder.DropIndex(
                name: "IX_PersonasEmbargos_UsuarioAltaId",
                table: "PersonasEmbargos");

            migrationBuilder.DropIndex(
                name: "IX_PersonasEmbargos_UsuarioBajaId",
                table: "PersonasEmbargos");

            migrationBuilder.DropIndex(
                name: "IX_PersonasEmbargos_UsuarioModificaId",
                table: "PersonasEmbargos");

            migrationBuilder.DropColumn(
                name: "UsuarioAltaId",
                table: "PersonasEmbargos");

            migrationBuilder.DropColumn(
                name: "UsuarioBajaId",
                table: "PersonasEmbargos");

            migrationBuilder.DropColumn(
                name: "UsuarioModificaId",
                table: "PersonasEmbargos");
        }
    }
}
