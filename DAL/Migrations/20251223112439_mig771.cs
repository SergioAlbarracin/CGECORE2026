using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig771 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<float>(
                name: "Valor88Hora",
                table: "EscalasCabecera",
                nullable: false,
                oldClrType: typeof(decimal));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Valor88Hora",
                table: "EscalasCabecera",
                nullable: false,
                oldClrType: typeof(float));
        }
    }
}
