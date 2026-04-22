using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig335 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NumeroODL",
                table: "ComprobantesServiciosBasicos",
                newName: "NumeroComprobanteESIDIF");

            migrationBuilder.AddColumn<string>(
                name: "EjercicioComprobanteESIDIF",
                table: "ComprobantesServiciosBasicos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TipoComprobanteESIDIFId",
                table: "ComprobantesServiciosBasicos",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TiposComprobantesESIDIF",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposComprobantesESIDIF", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ComprobantesServiciosBasicos_TipoComprobanteESIDIFId",
                table: "ComprobantesServiciosBasicos",
                column: "TipoComprobanteESIDIFId");

            migrationBuilder.AddForeignKey(
                name: "FK_ComprobantesServiciosBasicos_TiposComprobantesESIDIF_TipoComprobanteESIDIFId",
                table: "ComprobantesServiciosBasicos",
                column: "TipoComprobanteESIDIFId",
                principalTable: "TiposComprobantesESIDIF",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ComprobantesServiciosBasicos_TiposComprobantesESIDIF_TipoComprobanteESIDIFId",
                table: "ComprobantesServiciosBasicos");

            migrationBuilder.DropTable(
                name: "TiposComprobantesESIDIF");

            migrationBuilder.DropIndex(
                name: "IX_ComprobantesServiciosBasicos_TipoComprobanteESIDIFId",
                table: "ComprobantesServiciosBasicos");

            migrationBuilder.DropColumn(
                name: "EjercicioComprobanteESIDIF",
                table: "ComprobantesServiciosBasicos");

            migrationBuilder.DropColumn(
                name: "TipoComprobanteESIDIFId",
                table: "ComprobantesServiciosBasicos");

            migrationBuilder.RenameColumn(
                name: "NumeroComprobanteESIDIF",
                table: "ComprobantesServiciosBasicos",
                newName: "NumeroODL");
        }
    }
}
