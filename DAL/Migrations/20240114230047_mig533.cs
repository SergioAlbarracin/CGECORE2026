using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig533 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CodigoSIRHU",
                table: "TiposPlantas",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TipoTareaId",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodigoSIRHU",
                table: "Categorias",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TiposTareas",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    CodigoSIRHU = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposTareas", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Personas_TipoTareaId",
                table: "Personas",
                column: "TipoTareaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_TiposTareas_TipoTareaId",
                table: "Personas",
                column: "TipoTareaId",
                principalTable: "TiposTareas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_TiposTareas_TipoTareaId",
                table: "Personas");

            migrationBuilder.DropTable(
                name: "TiposTareas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_TipoTareaId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "CodigoSIRHU",
                table: "TiposPlantas");

            migrationBuilder.DropColumn(
                name: "TipoTareaId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "CodigoSIRHU",
                table: "Categorias");
        }
    }
}
