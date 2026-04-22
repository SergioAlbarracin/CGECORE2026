using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig100 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RendicionId",
                table: "ViaticosCabecera",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RendicionViaticos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Fecha = table.Column<DateTime>(nullable: false),
                    Rendicion = table.Column<DateTime>(nullable: false),
                    ElevacionCGE = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RendicionViaticos", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ViaticosCabecera_RendicionId",
                table: "ViaticosCabecera",
                column: "RendicionId");

            migrationBuilder.AddForeignKey(
                name: "FK_ViaticosCabecera_RendicionViaticos_RendicionId",
                table: "ViaticosCabecera",
                column: "RendicionId",
                principalTable: "RendicionViaticos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ViaticosCabecera_RendicionViaticos_RendicionId",
                table: "ViaticosCabecera");

            migrationBuilder.DropTable(
                name: "RendicionViaticos");

            migrationBuilder.DropIndex(
                name: "IX_ViaticosCabecera_RendicionId",
                table: "ViaticosCabecera");

            migrationBuilder.DropColumn(
                name: "RendicionId",
                table: "ViaticosCabecera");
        }
    }
}
