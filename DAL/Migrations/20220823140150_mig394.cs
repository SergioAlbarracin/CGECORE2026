using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig394 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Credito",
                table: "SolicitudesPresupuestariasRenglones",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "TareasId",
                table: "EstructurasProgramaticas",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Tareas",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    Codigo = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tareas", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EstructurasProgramaticas_TareasId",
                table: "EstructurasProgramaticas",
                column: "TareasId");

            migrationBuilder.AddForeignKey(
                name: "FK_EstructurasProgramaticas_Tareas_TareasId",
                table: "EstructurasProgramaticas",
                column: "TareasId",
                principalTable: "Tareas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EstructurasProgramaticas_Tareas_TareasId",
                table: "EstructurasProgramaticas");

            migrationBuilder.DropTable(
                name: "Tareas");

            migrationBuilder.DropIndex(
                name: "IX_EstructurasProgramaticas_TareasId",
                table: "EstructurasProgramaticas");

            migrationBuilder.DropColumn(
                name: "Credito",
                table: "SolicitudesPresupuestariasRenglones");

            migrationBuilder.DropColumn(
                name: "TareasId",
                table: "EstructurasProgramaticas");
        }
    }
}
