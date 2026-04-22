using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig93 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Calle",
                table: "Unidades",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodigoPostal",
                table: "Unidades",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FAX",
                table: "Unidades",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Localidad",
                table: "Unidades",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Numero",
                table: "Unidades",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProvinciaId",
                table: "Unidades",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Telefono",
                table: "Unidades",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EstadoCivilId",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SexoId",
                table: "Personas",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TipoDocumentoId",
                table: "Personas",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Provincias",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nomnre = table.Column<string>(nullable: true),
                    CodigoBNA = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Provincias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposDocumento",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    CodigoBNA = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposDocumento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposEstadosCiviles",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    CodigoBNA = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposEstadosCiviles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposSexo",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    CodigoBNA = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposSexo", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Unidades_ProvinciaId",
                table: "Unidades",
                column: "ProvinciaId");

            migrationBuilder.CreateIndex(
                name: "IX_Personas_EstadoCivilId",
                table: "Personas",
                column: "EstadoCivilId");

            migrationBuilder.CreateIndex(
                name: "IX_Personas_SexoId",
                table: "Personas",
                column: "SexoId");

            migrationBuilder.CreateIndex(
                name: "IX_Personas_TipoDocumentoId",
                table: "Personas",
                column: "TipoDocumentoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_TiposEstadosCiviles_EstadoCivilId",
                table: "Personas",
                column: "EstadoCivilId",
                principalTable: "TiposEstadosCiviles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_TiposSexo_SexoId",
                table: "Personas",
                column: "SexoId",
                principalTable: "TiposSexo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_TiposDocumento_TipoDocumentoId",
                table: "Personas",
                column: "TipoDocumentoId",
                principalTable: "TiposDocumento",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Unidades_Provincias_ProvinciaId",
                table: "Unidades",
                column: "ProvinciaId",
                principalTable: "Provincias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_TiposEstadosCiviles_EstadoCivilId",
                table: "Personas");

            migrationBuilder.DropForeignKey(
                name: "FK_Personas_TiposSexo_SexoId",
                table: "Personas");

            migrationBuilder.DropForeignKey(
                name: "FK_Personas_TiposDocumento_TipoDocumentoId",
                table: "Personas");

            migrationBuilder.DropForeignKey(
                name: "FK_Unidades_Provincias_ProvinciaId",
                table: "Unidades");

            migrationBuilder.DropTable(
                name: "Provincias");

            migrationBuilder.DropTable(
                name: "TiposDocumento");

            migrationBuilder.DropTable(
                name: "TiposEstadosCiviles");

            migrationBuilder.DropTable(
                name: "TiposSexo");

            migrationBuilder.DropIndex(
                name: "IX_Unidades_ProvinciaId",
                table: "Unidades");

            migrationBuilder.DropIndex(
                name: "IX_Personas_EstadoCivilId",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_SexoId",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_TipoDocumentoId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "Calle",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "CodigoPostal",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "FAX",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "Localidad",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "Numero",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "ProvinciaId",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "Telefono",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "EstadoCivilId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "SexoId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "TipoDocumentoId",
                table: "Personas");
        }
    }
}
