using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig385 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ZonaAFIPId",
                table: "Unidades",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CondicionAFIPId",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CondicionesAFIP",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CondicionesAFIP", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ZonasAFIP",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nomnre = table.Column<string>(nullable: true),
                    CodigoAFIP = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ZonasAFIP", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Unidades_ZonaAFIPId",
                table: "Unidades",
                column: "ZonaAFIPId");

            migrationBuilder.CreateIndex(
                name: "IX_Personas_CondicionAFIPId",
                table: "Personas",
                column: "CondicionAFIPId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_CondicionesAFIP_CondicionAFIPId",
                table: "Personas",
                column: "CondicionAFIPId",
                principalTable: "CondicionesAFIP",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Unidades_ZonasAFIP_ZonaAFIPId",
                table: "Unidades",
                column: "ZonaAFIPId",
                principalTable: "ZonasAFIP",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_CondicionesAFIP_CondicionAFIPId",
                table: "Personas");

            migrationBuilder.DropForeignKey(
                name: "FK_Unidades_ZonasAFIP_ZonaAFIPId",
                table: "Unidades");

            migrationBuilder.DropTable(
                name: "CondicionesAFIP");

            migrationBuilder.DropTable(
                name: "ZonasAFIP");

            migrationBuilder.DropIndex(
                name: "IX_Unidades_ZonaAFIPId",
                table: "Unidades");

            migrationBuilder.DropIndex(
                name: "IX_Personas_CondicionAFIPId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "ZonaAFIPId",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "CondicionAFIPId",
                table: "Personas");
        }
    }
}
