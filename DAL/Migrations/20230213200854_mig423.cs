using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig423 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MesesTiempoMinimo",
                table: "TiempoMinimoGradoMaximo",
                newName: "MesesTiempoMinimoCuerpoProfesional");

            migrationBuilder.RenameColumn(
                name: "GradoMaximo",
                table: "TiempoMinimoGradoMaximo",
                newName: "GradoMaximoCuerpoProfesional");

            migrationBuilder.AddColumn<bool>(
                name: "GradoMaximoCuerpoComando",
                table: "TiempoMinimoGradoMaximo",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "MesesTiempoMinimoCuerpoComando",
                table: "TiempoMinimoGradoMaximo",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "CuerpoComando",
                table: "ArmasEspecialidades",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CuerpoProfesional",
                table: "ArmasEspecialidades",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GradoMaximoCuerpoComando",
                table: "TiempoMinimoGradoMaximo");

            migrationBuilder.DropColumn(
                name: "MesesTiempoMinimoCuerpoComando",
                table: "TiempoMinimoGradoMaximo");

            migrationBuilder.DropColumn(
                name: "CuerpoComando",
                table: "ArmasEspecialidades");

            migrationBuilder.DropColumn(
                name: "CuerpoProfesional",
                table: "ArmasEspecialidades");

            migrationBuilder.RenameColumn(
                name: "MesesTiempoMinimoCuerpoProfesional",
                table: "TiempoMinimoGradoMaximo",
                newName: "MesesTiempoMinimo");

            migrationBuilder.RenameColumn(
                name: "GradoMaximoCuerpoProfesional",
                table: "TiempoMinimoGradoMaximo",
                newName: "GradoMaximo");
        }
    }
}
