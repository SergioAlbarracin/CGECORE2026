using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig653 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ItemsAnexo1",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    SistemaId = table.Column<int>(nullable: true),
                    PerfilId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemsAnexo1", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemsAnexo1_Perfiles_PerfilId",
                        column: x => x.PerfilId,
                        principalTable: "Perfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemsAnexo1_Modulos_SistemaId",
                        column: x => x.SistemaId,
                        principalTable: "Modulos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tiposAnexo1",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tiposAnexo1", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Anexo1",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TipoId = table.Column<int>(nullable: true),
                    SolicitanteId = table.Column<long>(nullable: true),
                    DNI = table.Column<int>(nullable: false),
                    Apellido = table.Column<string>(nullable: true),
                    Nombres = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    Celular = table.Column<string>(nullable: true),
                    FechaHora = table.Column<DateTime>(nullable: true),
                    JSAFFirmanteId = table.Column<long>(nullable: true),
                    FirmadoJSAF = table.Column<DateTime>(nullable: true),
                    Baja = table.Column<DateTime>(nullable: true),
                    AutorizadorId = table.Column<long>(nullable: true),
                    Autorizado = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Anexo1", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Anexo1_Personas_AutorizadorId",
                        column: x => x.AutorizadorId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Anexo1_Personas_JSAFFirmanteId",
                        column: x => x.JSAFFirmanteId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Anexo1_Personas_SolicitanteId",
                        column: x => x.SolicitanteId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Anexo1_tiposAnexo1_TipoId",
                        column: x => x.TipoId,
                        principalTable: "tiposAnexo1",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Anexo1Items",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CabeceraId = table.Column<int>(nullable: true),
                    ItemId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Anexo1Items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Anexo1Items_Anexo1_CabeceraId",
                        column: x => x.CabeceraId,
                        principalTable: "Anexo1",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Anexo1Items_ItemsAnexo1_ItemId",
                        column: x => x.ItemId,
                        principalTable: "ItemsAnexo1",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Anexo1_AutorizadorId",
                table: "Anexo1",
                column: "AutorizadorId");

            migrationBuilder.CreateIndex(
                name: "IX_Anexo1_JSAFFirmanteId",
                table: "Anexo1",
                column: "JSAFFirmanteId");

            migrationBuilder.CreateIndex(
                name: "IX_Anexo1_SolicitanteId",
                table: "Anexo1",
                column: "SolicitanteId");

            migrationBuilder.CreateIndex(
                name: "IX_Anexo1_TipoId",
                table: "Anexo1",
                column: "TipoId");

            migrationBuilder.CreateIndex(
                name: "IX_Anexo1Items_CabeceraId",
                table: "Anexo1Items",
                column: "CabeceraId");

            migrationBuilder.CreateIndex(
                name: "IX_Anexo1Items_ItemId",
                table: "Anexo1Items",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsAnexo1_PerfilId",
                table: "ItemsAnexo1",
                column: "PerfilId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsAnexo1_SistemaId",
                table: "ItemsAnexo1",
                column: "SistemaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Anexo1Items");

            migrationBuilder.DropTable(
                name: "Anexo1");

            migrationBuilder.DropTable(
                name: "ItemsAnexo1");

            migrationBuilder.DropTable(
                name: "tiposAnexo1");
        }
    }
}
