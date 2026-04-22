using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig736 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MateoPreguntaFrecuenteId",
                table: "MensajesMateo",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MensajesMateo_MateoPreguntaFrecuenteId",
                table: "MensajesMateo",
                column: "MateoPreguntaFrecuenteId");

            migrationBuilder.AddForeignKey(
                name: "FK_MensajesMateo_MateoPreguntasFrecuentes_MateoPreguntaFrecuenteId",
                table: "MensajesMateo",
                column: "MateoPreguntaFrecuenteId",
                principalTable: "MateoPreguntasFrecuentes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MensajesMateo_MateoPreguntasFrecuentes_MateoPreguntaFrecuenteId",
                table: "MensajesMateo");

            migrationBuilder.DropIndex(
                name: "IX_MensajesMateo_MateoPreguntaFrecuenteId",
                table: "MensajesMateo");

            migrationBuilder.DropColumn(
                name: "MateoPreguntaFrecuenteId",
                table: "MensajesMateo");
        }
    }
}
