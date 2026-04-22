using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig45 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipoLoginId",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CGE",
                table: "Perfiles",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LDAP",
                table: "Perfiles",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "TiposLogin",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposLogin", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Personas_TipoLoginId",
                table: "Personas",
                column: "TipoLoginId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_TiposLogin_TipoLoginId",
                table: "Personas",
                column: "TipoLoginId",
                principalTable: "TiposLogin",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_TiposLogin_TipoLoginId",
                table: "Personas");

            migrationBuilder.DropTable(
                name: "TiposLogin");

            migrationBuilder.DropIndex(
                name: "IX_Personas_TipoLoginId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "TipoLoginId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "CGE",
                table: "Perfiles");

            migrationBuilder.DropColumn(
                name: "LDAP",
                table: "Perfiles");
        }
    }
}
