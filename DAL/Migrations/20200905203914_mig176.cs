using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MicPersonas20.Migrations
{
    public partial class mig176 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CatalogoArgentinaCompra",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Clase = table.Column<int>(nullable: false),
                    Item = table.Column<int>(nullable: false),
                    IPP = table.Column<int>(nullable: false),
                    Descripcion = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogoArgentinaCompra", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClasificadorGastos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Inciso = table.Column<int>(nullable: false),
                    PartidaPrincipal = table.Column<int>(nullable: false),
                    PartidaParcial = table.Column<int>(nullable: false),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClasificadorGastos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EstadosCRE",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosCRE", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrdenTransferencia",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Fecha = table.Column<DateTime>(nullable: false),
                    PromotorId = table.Column<int>(nullable: true),
                    EjecutorId = table.Column<int>(nullable: true),
                    ReceptorId = table.Column<int>(nullable: true),
                    Observaciones = table.Column<string>(nullable: true),
                    TokenDocumento = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenTransferencia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdenTransferencia_Unidades_EjecutorId",
                        column: x => x.EjecutorId,
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenTransferencia_Unidades_PromotorId",
                        column: x => x.PromotorId,
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenTransferencia_Unidades_ReceptorId",
                        column: x => x.ReceptorId,
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrigenesIngresos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrigenesIngresos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Propiedades",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Propiedades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Proveedores",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    RazonSocial = table.Column<string>(nullable: true),
                    CUIT = table.Column<string>(nullable: true),
                    Domicilio = table.Column<string>(nullable: true),
                    Localidad = table.Column<string>(nullable: true),
                    eMail = table.Column<string>(nullable: true),
                    Telefonos = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proveedores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposDepositos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposDepositos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposEfectos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposEfectos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposMovimientoInventiario",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposMovimientoInventiario", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UnidadesMedida",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnidadesMedida", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrdenesCarga",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    OrdenTransferenciaId = table.Column<int>(nullable: true),
                    Fecha = table.Column<DateTime>(nullable: false),
                    DescripcionTransporte = table.Column<string>(nullable: true),
                    TokenDocumento = table.Column<string>(nullable: true),
                    Observaciones = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesCarga", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdenesCarga_OrdenTransferencia_OrdenTransferenciaId",
                        column: x => x.OrdenTransferenciaId,
                        principalTable: "OrdenTransferencia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrdenesCompra",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Numero = table.Column<string>(nullable: true),
                    Fecha = table.Column<DateTime>(nullable: false),
                    ProveedorId = table.Column<int>(nullable: true),
                    SAFId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesCompra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdenesCompra_Proveedores_ProveedorId",
                        column: x => x.ProveedorId,
                        principalTable: "Proveedores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesCompra_SAF_SAFId",
                        column: x => x.SAFId,
                        principalTable: "SAF",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Depositos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TipoDepositoId = table.Column<int>(nullable: true),
                    Nombre = table.Column<string>(nullable: true),
                    UnidadId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Depositos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Depositos_TiposDepositos_TipoDepositoId",
                        column: x => x.TipoDepositoId,
                        principalTable: "TiposDepositos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Depositos_Unidades_UnidadId",
                        column: x => x.UnidadId,
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GruposComodidad",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TipoEfectoId = table.Column<int>(nullable: true),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GruposComodidad", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GruposComodidad_TiposEfectos_TipoEfectoId",
                        column: x => x.TipoEfectoId,
                        principalTable: "TiposEfectos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrdenesRecepcion",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Fecha = table.Column<DateTime>(nullable: false),
                    OrdenCargaId = table.Column<int>(nullable: true),
                    Descripcion = table.Column<string>(nullable: true),
                    TokenDocumento = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesRecepcion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdenesRecepcion_OrdenesCarga_OrdenCargaId",
                        column: x => x.OrdenCargaId,
                        principalTable: "OrdenesCarga",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Ingresos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Fecha = table.Column<DateTime>(nullable: false),
                    UnidadId = table.Column<int>(nullable: true),
                    OrigenId = table.Column<int>(nullable: true),
                    OrdenCompraId = table.Column<int>(nullable: true),
                    ProveedorId = table.Column<int>(nullable: true),
                    Descripcion = table.Column<string>(nullable: true),
                    TokenDocumento = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingresos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ingresos_OrdenesCompra_OrdenCompraId",
                        column: x => x.OrdenCompraId,
                        principalTable: "OrdenesCompra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ingresos_OrigenesIngresos_OrigenId",
                        column: x => x.OrigenId,
                        principalTable: "OrigenesIngresos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ingresos_Proveedores_ProveedorId",
                        column: x => x.ProveedorId,
                        principalTable: "Proveedores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ingresos_Unidades_UnidadId",
                        column: x => x.UnidadId,
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DepositosSectores",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    DepositoId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepositosSectores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DepositosSectores_Depositos_DepositoId",
                        column: x => x.DepositoId,
                        principalTable: "Depositos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Efectos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true),
                    GrupoComodidadId = table.Column<int>(nullable: true),
                    ImputacionId = table.Column<int>(nullable: true),
                    Descripcion = table.Column<string>(nullable: true),
                    UnidadMedidaId = table.Column<int>(nullable: true),
                    ArgentinaCompraId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Efectos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Efectos_CatalogoArgentinaCompra_ArgentinaCompraId",
                        column: x => x.ArgentinaCompraId,
                        principalTable: "CatalogoArgentinaCompra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Efectos_GruposComodidad_GrupoComodidadId",
                        column: x => x.GrupoComodidadId,
                        principalTable: "GruposComodidad",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Efectos_ClasificadorGastos_ImputacionId",
                        column: x => x.ImputacionId,
                        principalTable: "ClasificadorGastos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Efectos_UnidadesMedida_UnidadMedidaId",
                        column: x => x.UnidadMedidaId,
                        principalTable: "UnidadesMedida",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EfectosPropiedades",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    EfectoId = table.Column<int>(nullable: true),
                    PropiedadId = table.Column<int>(nullable: true),
                    Valor = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EfectosPropiedades", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EfectosPropiedades_Efectos_EfectoId",
                        column: x => x.EfectoId,
                        principalTable: "Efectos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EfectosPropiedades_Propiedades_PropiedadId",
                        column: x => x.PropiedadId,
                        principalTable: "Propiedades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Inventario",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Fecha = table.Column<DateTime>(nullable: false),
                    EfectoId = table.Column<int>(nullable: true),
                    DepositoSectorId = table.Column<int>(nullable: true),
                    Cantidad = table.Column<decimal>(nullable: false),
                    TipoMovimientoId = table.Column<int>(nullable: true),
                    Observaciones = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inventario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Inventario_DepositosSectores_DepositoSectorId",
                        column: x => x.DepositoSectorId,
                        principalTable: "DepositosSectores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Inventario_Efectos_EfectoId",
                        column: x => x.EfectoId,
                        principalTable: "Efectos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Inventario_TiposMovimientoInventiario_TipoMovimientoId",
                        column: x => x.TipoMovimientoId,
                        principalTable: "TiposMovimientoInventiario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrdenesCompraRenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    OrdenCompraId = table.Column<int>(nullable: true),
                    EfectoId = table.Column<int>(nullable: true),
                    NumeroRenglon = table.Column<int>(nullable: false),
                    Observaciones = table.Column<string>(nullable: true),
                    Cantidad = table.Column<decimal>(nullable: false),
                    PrecioUnitario = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesCompraRenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdenesCompraRenglones_Efectos_EfectoId",
                        column: x => x.EfectoId,
                        principalTable: "Efectos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesCompraRenglones_OrdenesCompra_OrdenCompraId",
                        column: x => x.OrdenCompraId,
                        principalTable: "OrdenesCompra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrdenTransferenciaRenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    EfectoId = table.Column<int>(nullable: true),
                    Cantidad = table.Column<decimal>(nullable: false),
                    Observaciones = table.Column<string>(nullable: true),
                    InventarioId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenTransferenciaRenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdenTransferenciaRenglones_Efectos_EfectoId",
                        column: x => x.EfectoId,
                        principalTable: "Efectos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenTransferenciaRenglones_Inventario_InventarioId",
                        column: x => x.InventarioId,
                        principalTable: "Inventario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IngresosRenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    OrdenCompraRenglonId = table.Column<int>(nullable: true),
                    EfectoId = table.Column<int>(nullable: true),
                    CantidadPrevista = table.Column<decimal>(nullable: false),
                    CantidadIngresada = table.Column<decimal>(nullable: false),
                    DepositoSectorId = table.Column<int>(nullable: true),
                    PrecioUnitario = table.Column<decimal>(nullable: false),
                    Descripcion = table.Column<string>(nullable: true),
                    InventarioId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IngresosRenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IngresosRenglones_DepositosSectores_DepositoSectorId",
                        column: x => x.DepositoSectorId,
                        principalTable: "DepositosSectores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IngresosRenglones_Efectos_EfectoId",
                        column: x => x.EfectoId,
                        principalTable: "Efectos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IngresosRenglones_Inventario_InventarioId",
                        column: x => x.InventarioId,
                        principalTable: "Inventario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IngresosRenglones_OrdenesCompraRenglones_OrdenCompraRenglonId",
                        column: x => x.OrdenCompraRenglonId,
                        principalTable: "OrdenesCompraRenglones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrdenesCargaRenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    OrdenCargaId = table.Column<int>(nullable: true),
                    RenglonId = table.Column<int>(nullable: true),
                    DepositoSectorId = table.Column<int>(nullable: true),
                    EfectoId = table.Column<int>(nullable: true),
                    Cantidad = table.Column<decimal>(nullable: false),
                    InventarioId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesCargaRenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdenesCargaRenglones_DepositosSectores_DepositoSectorId",
                        column: x => x.DepositoSectorId,
                        principalTable: "DepositosSectores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesCargaRenglones_Efectos_EfectoId",
                        column: x => x.EfectoId,
                        principalTable: "Efectos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesCargaRenglones_Inventario_InventarioId",
                        column: x => x.InventarioId,
                        principalTable: "Inventario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesCargaRenglones_OrdenesCarga_OrdenCargaId",
                        column: x => x.OrdenCargaId,
                        principalTable: "OrdenesCarga",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesCargaRenglones_OrdenTransferenciaRenglones_RenglonId",
                        column: x => x.RenglonId,
                        principalTable: "OrdenTransferenciaRenglones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProcesoCRERenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    RenglonId = table.Column<int>(nullable: true),
                    CantidadAprobada = table.Column<decimal>(nullable: false),
                    Observaciones = table.Column<string>(nullable: true),
                    InventarioId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcesoCRERenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcesoCRERenglones_Inventario_InventarioId",
                        column: x => x.InventarioId,
                        principalTable: "Inventario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProcesoCRERenglones_IngresosRenglones_RenglonId",
                        column: x => x.RenglonId,
                        principalTable: "IngresosRenglones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrdenesRecepcionRenglones",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    OrdenCargaRenglonId = table.Column<int>(nullable: true),
                    EfectoId = table.Column<int>(nullable: true),
                    CantidadPrevista = table.Column<decimal>(nullable: false),
                    CantidadIngresada = table.Column<decimal>(nullable: false),
                    Descripcion = table.Column<string>(nullable: true),
                    InventarioId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesRecepcionRenglones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdenesRecepcionRenglones_Efectos_EfectoId",
                        column: x => x.EfectoId,
                        principalTable: "Efectos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesRecepcionRenglones_Inventario_InventarioId",
                        column: x => x.InventarioId,
                        principalTable: "Inventario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesRecepcionRenglones_OrdenesCargaRenglones_OrdenCargaRenglonId",
                        column: x => x.OrdenCargaRenglonId,
                        principalTable: "OrdenesCargaRenglones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Depositos_TipoDepositoId",
                table: "Depositos",
                column: "TipoDepositoId");

            migrationBuilder.CreateIndex(
                name: "IX_Depositos_UnidadId",
                table: "Depositos",
                column: "UnidadId");

            migrationBuilder.CreateIndex(
                name: "IX_DepositosSectores_DepositoId",
                table: "DepositosSectores",
                column: "DepositoId");

            migrationBuilder.CreateIndex(
                name: "IX_Efectos_ArgentinaCompraId",
                table: "Efectos",
                column: "ArgentinaCompraId");

            migrationBuilder.CreateIndex(
                name: "IX_Efectos_GrupoComodidadId",
                table: "Efectos",
                column: "GrupoComodidadId");

            migrationBuilder.CreateIndex(
                name: "IX_Efectos_ImputacionId",
                table: "Efectos",
                column: "ImputacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Efectos_UnidadMedidaId",
                table: "Efectos",
                column: "UnidadMedidaId");

            migrationBuilder.CreateIndex(
                name: "IX_EfectosPropiedades_EfectoId",
                table: "EfectosPropiedades",
                column: "EfectoId");

            migrationBuilder.CreateIndex(
                name: "IX_EfectosPropiedades_PropiedadId",
                table: "EfectosPropiedades",
                column: "PropiedadId");

            migrationBuilder.CreateIndex(
                name: "IX_GruposComodidad_TipoEfectoId",
                table: "GruposComodidad",
                column: "TipoEfectoId");

            migrationBuilder.CreateIndex(
                name: "IX_Ingresos_OrdenCompraId",
                table: "Ingresos",
                column: "OrdenCompraId");

            migrationBuilder.CreateIndex(
                name: "IX_Ingresos_OrigenId",
                table: "Ingresos",
                column: "OrigenId");

            migrationBuilder.CreateIndex(
                name: "IX_Ingresos_ProveedorId",
                table: "Ingresos",
                column: "ProveedorId");

            migrationBuilder.CreateIndex(
                name: "IX_Ingresos_UnidadId",
                table: "Ingresos",
                column: "UnidadId");

            migrationBuilder.CreateIndex(
                name: "IX_IngresosRenglones_DepositoSectorId",
                table: "IngresosRenglones",
                column: "DepositoSectorId");

            migrationBuilder.CreateIndex(
                name: "IX_IngresosRenglones_EfectoId",
                table: "IngresosRenglones",
                column: "EfectoId");

            migrationBuilder.CreateIndex(
                name: "IX_IngresosRenglones_InventarioId",
                table: "IngresosRenglones",
                column: "InventarioId");

            migrationBuilder.CreateIndex(
                name: "IX_IngresosRenglones_OrdenCompraRenglonId",
                table: "IngresosRenglones",
                column: "OrdenCompraRenglonId");

            migrationBuilder.CreateIndex(
                name: "IX_Inventario_DepositoSectorId",
                table: "Inventario",
                column: "DepositoSectorId");

            migrationBuilder.CreateIndex(
                name: "IX_Inventario_EfectoId",
                table: "Inventario",
                column: "EfectoId");

            migrationBuilder.CreateIndex(
                name: "IX_Inventario_TipoMovimientoId",
                table: "Inventario",
                column: "TipoMovimientoId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesCarga_OrdenTransferenciaId",
                table: "OrdenesCarga",
                column: "OrdenTransferenciaId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesCargaRenglones_DepositoSectorId",
                table: "OrdenesCargaRenglones",
                column: "DepositoSectorId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesCargaRenglones_EfectoId",
                table: "OrdenesCargaRenglones",
                column: "EfectoId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesCargaRenglones_InventarioId",
                table: "OrdenesCargaRenglones",
                column: "InventarioId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesCargaRenglones_OrdenCargaId",
                table: "OrdenesCargaRenglones",
                column: "OrdenCargaId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesCargaRenglones_RenglonId",
                table: "OrdenesCargaRenglones",
                column: "RenglonId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesCompra_ProveedorId",
                table: "OrdenesCompra",
                column: "ProveedorId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesCompra_SAFId",
                table: "OrdenesCompra",
                column: "SAFId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesCompraRenglones_EfectoId",
                table: "OrdenesCompraRenglones",
                column: "EfectoId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesCompraRenglones_OrdenCompraId",
                table: "OrdenesCompraRenglones",
                column: "OrdenCompraId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesRecepcion_OrdenCargaId",
                table: "OrdenesRecepcion",
                column: "OrdenCargaId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesRecepcionRenglones_EfectoId",
                table: "OrdenesRecepcionRenglones",
                column: "EfectoId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesRecepcionRenglones_InventarioId",
                table: "OrdenesRecepcionRenglones",
                column: "InventarioId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesRecepcionRenglones_OrdenCargaRenglonId",
                table: "OrdenesRecepcionRenglones",
                column: "OrdenCargaRenglonId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenTransferencia_EjecutorId",
                table: "OrdenTransferencia",
                column: "EjecutorId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenTransferencia_PromotorId",
                table: "OrdenTransferencia",
                column: "PromotorId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenTransferencia_ReceptorId",
                table: "OrdenTransferencia",
                column: "ReceptorId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenTransferenciaRenglones_EfectoId",
                table: "OrdenTransferenciaRenglones",
                column: "EfectoId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenTransferenciaRenglones_InventarioId",
                table: "OrdenTransferenciaRenglones",
                column: "InventarioId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcesoCRERenglones_InventarioId",
                table: "ProcesoCRERenglones",
                column: "InventarioId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcesoCRERenglones_RenglonId",
                table: "ProcesoCRERenglones",
                column: "RenglonId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EfectosPropiedades");

            migrationBuilder.DropTable(
                name: "EstadosCRE");

            migrationBuilder.DropTable(
                name: "Ingresos");

            migrationBuilder.DropTable(
                name: "OrdenesRecepcion");

            migrationBuilder.DropTable(
                name: "OrdenesRecepcionRenglones");

            migrationBuilder.DropTable(
                name: "ProcesoCRERenglones");

            migrationBuilder.DropTable(
                name: "Propiedades");

            migrationBuilder.DropTable(
                name: "OrigenesIngresos");

            migrationBuilder.DropTable(
                name: "OrdenesCargaRenglones");

            migrationBuilder.DropTable(
                name: "IngresosRenglones");

            migrationBuilder.DropTable(
                name: "OrdenesCarga");

            migrationBuilder.DropTable(
                name: "OrdenTransferenciaRenglones");

            migrationBuilder.DropTable(
                name: "OrdenesCompraRenglones");

            migrationBuilder.DropTable(
                name: "OrdenTransferencia");

            migrationBuilder.DropTable(
                name: "Inventario");

            migrationBuilder.DropTable(
                name: "OrdenesCompra");

            migrationBuilder.DropTable(
                name: "DepositosSectores");

            migrationBuilder.DropTable(
                name: "Efectos");

            migrationBuilder.DropTable(
                name: "TiposMovimientoInventiario");

            migrationBuilder.DropTable(
                name: "Proveedores");

            migrationBuilder.DropTable(
                name: "Depositos");

            migrationBuilder.DropTable(
                name: "CatalogoArgentinaCompra");

            migrationBuilder.DropTable(
                name: "GruposComodidad");

            migrationBuilder.DropTable(
                name: "ClasificadorGastos");

            migrationBuilder.DropTable(
                name: "UnidadesMedida");

            migrationBuilder.DropTable(
                name: "TiposDepositos");

            migrationBuilder.DropTable(
                name: "TiposEfectos");
        }
    }
}
