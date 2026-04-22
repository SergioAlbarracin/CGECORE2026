using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig356 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GradoCivilId",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "GradosCiviles",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradosCiviles", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Personas_GradoCivilId",
                table: "Personas",
                column: "GradoCivilId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_GradosCiviles_GradoCivilId",
                table: "Personas",
                column: "GradoCivilId",
                principalTable: "GradosCiviles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_GradosCiviles_GradoCivilId",
                table: "Personas");

            migrationBuilder.DropTable(
                name: "GradosCiviles");

            migrationBuilder.DropIndex(
                name: "IX_Personas_GradoCivilId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "GradoCivilId",
                table: "Personas");
        }
    }
}
