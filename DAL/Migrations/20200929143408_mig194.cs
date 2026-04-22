using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig194 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CodigoIOSFA",
                table: "TiposDocumento",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TipoId",
                table: "Escalafones",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TiposPersonal",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    CodigoIOSFA = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposPersonal", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Escalafones_TipoId",
                table: "Escalafones",
                column: "TipoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Escalafones_TiposPersonal_TipoId",
                table: "Escalafones",
                column: "TipoId",
                principalTable: "TiposPersonal",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Escalafones_TiposPersonal_TipoId",
                table: "Escalafones");

            migrationBuilder.DropTable(
                name: "TiposPersonal");

            migrationBuilder.DropIndex(
                name: "IX_Escalafones_TipoId",
                table: "Escalafones");

            migrationBuilder.DropColumn(
                name: "CodigoIOSFA",
                table: "TiposDocumento");

            migrationBuilder.DropColumn(
                name: "TipoId",
                table: "Escalafones");
        }
    }
}
