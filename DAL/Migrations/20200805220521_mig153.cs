using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig153 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipoId",
                table: "LiquidacionesMensuales",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TiposLiquidaciones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    Principal = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposLiquidaciones", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesMensuales_TipoId",
                table: "LiquidacionesMensuales",
                column: "TipoId");

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidacionesMensuales_TiposLiquidaciones_TipoId",
                table: "LiquidacionesMensuales",
                column: "TipoId",
                principalTable: "TiposLiquidaciones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiquidacionesMensuales_TiposLiquidaciones_TipoId",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropTable(
                name: "TiposLiquidaciones");

            migrationBuilder.DropIndex(
                name: "IX_LiquidacionesMensuales_TipoId",
                table: "LiquidacionesMensuales");

            migrationBuilder.DropColumn(
                name: "TipoId",
                table: "LiquidacionesMensuales");
        }
    }
}
