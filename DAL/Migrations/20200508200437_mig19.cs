using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig19 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SucursalBNAId",
                table: "Unidades",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SucursalesBNA",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Codigo = table.Column<string>(nullable: true),
                    Nombre = table.Column<string>(nullable: true),
                    Domicilio = table.Column<string>(nullable: true),
                    Jurisdiccion = table.Column<string>(nullable: true),
                    Localizacion = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SucursalesBNA", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Unidades_SucursalBNAId",
                table: "Unidades",
                column: "SucursalBNAId");

            migrationBuilder.AddForeignKey(
                name: "FK_Unidades_SucursalesBNA_SucursalBNAId",
                table: "Unidades",
                column: "SucursalBNAId",
                principalTable: "SucursalesBNA",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Unidades_SucursalesBNA_SucursalBNAId",
                table: "Unidades");

            migrationBuilder.DropTable(
                name: "SucursalesBNA");

            migrationBuilder.DropIndex(
                name: "IX_Unidades_SucursalBNAId",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "SucursalBNAId",
                table: "Unidades");
        }
    }
}
