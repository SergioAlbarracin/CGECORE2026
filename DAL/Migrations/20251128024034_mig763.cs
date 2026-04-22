using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig763 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipoLiquidacionViaticoId",
                table: "ViaticosCabecera",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TiposLiquidacionesViaticos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposLiquidacionesViaticos", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ViaticosCabecera_TipoLiquidacionViaticoId",
                table: "ViaticosCabecera",
                column: "TipoLiquidacionViaticoId");

            migrationBuilder.AddForeignKey(
                name: "FK_ViaticosCabecera_TiposLiquidacionesViaticos_TipoLiquidacionViaticoId",
                table: "ViaticosCabecera",
                column: "TipoLiquidacionViaticoId",
                principalTable: "TiposLiquidacionesViaticos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ViaticosCabecera_TiposLiquidacionesViaticos_TipoLiquidacionViaticoId",
                table: "ViaticosCabecera");

            migrationBuilder.DropTable(
                name: "TiposLiquidacionesViaticos");

            migrationBuilder.DropIndex(
                name: "IX_ViaticosCabecera_TipoLiquidacionViaticoId",
                table: "ViaticosCabecera");

            migrationBuilder.DropColumn(
                name: "TipoLiquidacionViaticoId",
                table: "ViaticosCabecera");
        }
    }
}
