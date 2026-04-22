using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig629 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GastosRepresentacionId",
                table: "PersonasExterior",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TiposGastosRepresentacion",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposGastosRepresentacion", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonasExterior_GastosRepresentacionId",
                table: "PersonasExterior",
                column: "GastosRepresentacionId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonasExterior_TiposGastosRepresentacion_GastosRepresentacionId",
                table: "PersonasExterior",
                column: "GastosRepresentacionId",
                principalTable: "TiposGastosRepresentacion",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonasExterior_TiposGastosRepresentacion_GastosRepresentacionId",
                table: "PersonasExterior");

            migrationBuilder.DropTable(
                name: "TiposGastosRepresentacion");

            migrationBuilder.DropIndex(
                name: "IX_PersonasExterior_GastosRepresentacionId",
                table: "PersonasExterior");

            migrationBuilder.DropColumn(
                name: "GastosRepresentacionId",
                table: "PersonasExterior");
        }
    }
}
