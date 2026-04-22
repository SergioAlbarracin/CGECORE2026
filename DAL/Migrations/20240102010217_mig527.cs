using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig527 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LiquidacionesFamiliaresCCD",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    PersonaId = table.Column<long>(nullable: true),
                    FamiliarId = table.Column<int>(nullable: true),
                    TipoParienteId = table.Column<int>(nullable: true),
                    Apellido = table.Column<string>(nullable: true),
                    Nombres = table.Column<string>(nullable: true),
                    DNI = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiquidacionesFamiliaresCCD", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LiquidacionesFamiliaresCCD_Familiares_FamiliarId",
                        column: x => x.FamiliarId,
                        principalTable: "Familiares",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiquidacionesFamiliaresCCD_LiquidacionesPersonas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "LiquidacionesPersonas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiquidacionesFamiliaresCCD_Parentescos_TipoParienteId",
                        column: x => x.TipoParienteId,
                        principalTable: "Parentescos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesFamiliaresCCD_FamiliarId",
                table: "LiquidacionesFamiliaresCCD",
                column: "FamiliarId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesFamiliaresCCD_PersonaId",
                table: "LiquidacionesFamiliaresCCD",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesFamiliaresCCD_TipoParienteId",
                table: "LiquidacionesFamiliaresCCD",
                column: "TipoParienteId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LiquidacionesFamiliaresCCD");
        }
    }
}
