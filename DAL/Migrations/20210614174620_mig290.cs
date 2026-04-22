using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig290 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CantidadGT",
                table: "EnviosBNA",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CantidadTR",
                table: "EnviosBNA",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "ImporteGT",
                table: "EnviosBNA",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ImporteTR",
                table: "EnviosBNA",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Observaciones",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ResponsableId",
                table: "EnviosBNA",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnviosBNA_ResponsableId",
                table: "EnviosBNA",
                column: "ResponsableId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnviosBNA_Personas_ResponsableId",
                table: "EnviosBNA",
                column: "ResponsableId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnviosBNA_Personas_ResponsableId",
                table: "EnviosBNA");

            migrationBuilder.DropIndex(
                name: "IX_EnviosBNA_ResponsableId",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "CantidadGT",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "CantidadTR",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "ImporteGT",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "ImporteTR",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "Observaciones",
                table: "EnviosBNA");

            migrationBuilder.DropColumn(
                name: "ResponsableId",
                table: "EnviosBNA");
        }
    }
}
