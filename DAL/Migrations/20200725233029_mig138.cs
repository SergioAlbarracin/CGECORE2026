using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig138 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DocumentacionRespaldatoria",
                table: "ViaticosCabecera",
                newName: "DocumentacionRespaldatoria2");

            migrationBuilder.AddColumn<byte[]>(
                name: "DocumentacionRespaldatoria1",
                table: "ViaticosCabecera",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DocumentacionRespaldatoria1",
                table: "ViaticosCabecera");

            migrationBuilder.RenameColumn(
                name: "DocumentacionRespaldatoria2",
                table: "ViaticosCabecera",
                newName: "DocumentacionRespaldatoria");
        }
    }
}
