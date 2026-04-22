using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig95 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DependeDeId",
                table: "Entidades",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Entidades_DependeDeId",
                table: "Entidades",
                column: "DependeDeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Entidades_Entidades_DependeDeId",
                table: "Entidades",
                column: "DependeDeId",
                principalTable: "Entidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Entidades_Entidades_DependeDeId",
                table: "Entidades");

            migrationBuilder.DropIndex(
                name: "IX_Entidades_DependeDeId",
                table: "Entidades");

            migrationBuilder.DropColumn(
                name: "DependeDeId",
                table: "Entidades");
        }
    }
}
