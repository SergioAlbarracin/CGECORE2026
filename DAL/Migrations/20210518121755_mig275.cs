using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig275 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipoId",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EnviosBNARenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CabeceraId = table.Column<int>(nullable: true),
                    PersonaId = table.Column<long>(nullable: true),
                    CBU = table.Column<string>(nullable: true),
                    SucursalId = table.Column<int>(nullable: true),
                    Importe = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnviosBNARenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnviosBNARenglones_EnviosBNA_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "EnviosBNA",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnviosBNARenglones_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnviosBNARenglones_SucursalesBNA_SucursalId",
                        column: x => x.SucursalId,
                        principalTable: "SucursalesBNA",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TiposEnvios",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    AtadoLiquidacion = table.Column<bool>(nullable: false),
                    Individual = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposEnvios", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EnviosBNA_TipoId",
                table: "EnviosBNA",
                column: "TipoId");

            migrationBuilder.CreateIndex(
                name: "IX_EnviosBNARenglones_CabeceraId",
                table: "EnviosBNARenglones",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_EnviosBNARenglones_PersonaId",
                table: "EnviosBNARenglones",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_EnviosBNARenglones_SucursalId",
                table: "EnviosBNARenglones",
                column: "SucursalId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnviosBNA_TiposEnvios_TipoId",
                table: "EnviosBNA",
                column: "TipoId",
                principalTable: "TiposEnvios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnviosBNA_TiposEnvios_TipoId",
                table: "EnviosBNA");

            migrationBuilder.DropTable(
                name: "EnviosBNARenglones");

            migrationBuilder.DropTable(
                name: "TiposEnvios");

            migrationBuilder.DropIndex(
                name: "IX_EnviosBNA_TipoId",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "TipoId",
                table: "EnviosBNA");
        }
    }
}
