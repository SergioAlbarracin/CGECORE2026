using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Commons.Identity;
using DAL.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DAL.Data
{
    public class MicPersonas20Context : CommonsDbContext<User>
    {
        public MicPersonas20Context(DbContextOptions<MicPersonas20Context> options)
            : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
        }
        public DbSet<ItemsAnexo1> ItemsAnexo1 { get; set; }
        public DbSet<TiposAnexo1> tiposAnexo1 { get; set; }
        public DbSet<Anexo1> Anexo1 { get; set; }
        public DbSet<DenuncuaDebito> DenuncuaDebito { get; set; }
        public DbSet<MensajesMateo> MensajesMateo { get; set; }
        public DbSet<MateoPreguntasFrecuentes> MateoPreguntasFrecuentes { get; set; }
        public DbSet<PersonasConfidencialidad> PersonasConfidencialidad { get; set; }
        public DbSet<EquiposValidacion> EquiposValidacion { get; set; }
        public DbSet<CertificadosLibreDeuda> CertificadosLibreDeuda { get; set; }
        public DbSet<CertificadosLibreDeudaRenglones> CertificadosLibreDeudaRenglones { get; set; }
        public DbSet<NivelEstudios> NivelEstudios { get; set; }
        public DbSet<Anexo1Items> Anexo1Items { get; set; }
        public DbSet<Modulos> Modulos { get; set; }
        public DbSet<Tutoriales> Tutoriales { get; set; }
        public DbSet<Anexos> Anexos { get; set; }
        public DbSet<TiposBajas> TiposBajas { get; set; }
        public DbSet<TiposGastosRepresentacion> TiposGastosRepresentacion { get; set; }
        public DbSet<TipoPais> TipoPais { get; set; }
        public DbSet<NivelesEscolaridad> NivelesEscolaridad { get; set; }
        public DbSet<ConceptosDGP> ConceptosDGP { get; set; }
        public DbSet<PorcentajesCalde> PorcentajesCalde { get; set; }
        public DbSet<TiposSegurosCabecera> TiposSegurosCabecera { get; set; }
        public DbSet<TiposDocentesCargo> TiposDocentesCargo { get; set; }
        public DbSet<FichasSeguros> FichasSeguros { get; set; }
        public DbSet<FichaBeneficiarios> FichaBeneficiarios { get; set; }
        public DbSet<TiposTareas> TiposTareas { get; set; }
        public DbSet<Tareas> Tareas { get; set; }
        public DbSet<AntiguedadesDocentes> AntiguedadesDocentes { get; set; }
        public DbSet<TiposSegurosRenglones> TiposSegurosRenglones { get; set; }
        public DbSet<PersonasSeguros> PersonasSeguros { get; set; }
        public DbSet<EnviosBNARenglones> EnviosBNARenglones { get; set; }
        public DbSet<TiposEnvios> TiposEnvios { get; set; }
        public DbSet<PersonasCuentasBancarias> PersonasCuentasBancarias { get; set; }
        public DbSet<PersonasCuentasHistorial> PersonasCuentasHistorial { get; set; }
        public DbSet<TablaGanancias> TablaGanancias { get; set; }
        public DbSet<TopesGanancias> TopesGanancias { get; set; }
        public DbSet<ValoresGanancias> ValoresGanancias { get; set; }
        public DbSet<PresentacionesGananciasDeducciones> PresentacionesGananciasDeducciones { get; set; }
        public DbSet<PresentacionesGananciasFamiliares> PresentacionesGananciasFamiliares { get; set; }
        public DbSet<PresentacionesGananciasEmpleadores> PresentacionesGananciasEmpleadores { get; set; }
        public DbSet<ConceptosDeducciones> ConceptosDeducciones { get; set; }
        public DbSet<ParentescosAFIP> ParentescosAFIP { get; set; }
        public DbSet<EmbajadoresCabecera> EmbajadoresCabecera { get; set; }
        public DbSet<EmbajadoresRenglones> EmbajadoresRenglones { get; set; }
        public DbSet<TiposDocumentoAFIP> TiposDocumentoAFIP { get; set; }
        public DbSet<DestinosSalariosFamiliares> DestinosSalariosFamiliares { get; set; }
        public DbSet<DestinosSalariosFamiliaresCabecera> DestinosSalariosFamiliaresCabecera { get; set; }
        public DbSet<DestinosSalariosFamiliaresRenglones> DestinosSalariosFamiliaresRenglones { get; set; }
        public DbSet<TiposEmbargos> TiposEmbargos { get; set; }
        public DbSet<Bancos> Bancos { get; set; }
        public DbSet<PersonasEmbargos> PersonasEmbargos { get; set; }
        public DbSet<EntidadesTiposDescuentos> EntidadesTiposDescuentos { get; set; }
        public DbSet<EscalasSeguros> EscalasSeguros { get; set; }
        public DbSet<EscalasAntiguedadDocentes> EscalasAntiguedadDocentes { get; set; }
        public DbSet<Paises> Paises { get; set; }
        public DbSet<PersonasExterior> PersonasExterior { get; set; }
        public DbSet<EscalasAlquileres> EscalasAlquileres { get; set; }
        public DbSet<ZonasUnidades> ZonasUnidades { get; set; }
        public DbSet<NivelesAlquileres> NivelesAlquileres { get; set; }
        public DbSet<RecibosAlquiler> RecibosAlquiler { get; set; }
        public DbSet<ContratosAlquiler> ContratosAlquiler { get; set; }
        public DbSet<DocumentosValidacion> DocumentosValidacion { get; set; }
        public DbSet<Coeficientes1305> Coeficientes1305 { get; set; }
        public DbSet<LiquidacionesAnexosDGAF> LiquidacionesAnexosDGAF { get; set; }
        public DbSet<AnexosDGAF> AnexosDGAF { get; set; }
        public DbSet<PersonasBinarios> PersonasBinarios { get; set; }
        public DbSet<TiposBinariosPersonas> TiposBinariosPersonas { get; set; }
        public DbSet<CertificadoEfectivizacionTraslado> CertificadoEfectivizacionTraslado { get; set; }
        public DbSet<CertificadEfectivizacionTrasladoPersonas> CertificadEfectivizacionTrasladoPersonas { get; set; }
        public DbSet<TiposPersonal> TiposPersonal { get; set; }
        public DbSet<TiposDocumentosValidacion> TiposDocumentosValidacion { get; set; }
        public DbSet<ArchivosTiposDocumentosValidacion> ArchivosTiposDocumentosValidacion { get; set; }
        public DbSet<EstadosCET> EstadosCET { get; set; }
        public DbSet<Bloqueos> Bloqueos { get; set; }
        public DbSet<ConceptosExcluyentes> ConceptosExcluyentes { get; set; }
        public DbSet<ConceptosExcluyentesRenglones> ConceptosExcluyentesRenglones { get; set; }
        public DbSet<NovedadesParaULH> NovedadesParaULH { get; set; }
        public DbSet<NovedadesMasivas> NovedadesMasivas { get; set; }
        public DbSet<DocumentosGlobales> DocumentosGlobales { get; set; }
        public DbSet<DependenciasULH> DependenciasULH { get; set; }
        public DbSet<Colores> Colores { get; set; }
        public DbSet<Novedades> Novedades { get; set; }
        public DbSet<Pasajes> Pasajes { get; set; }
        public DbSet<Traslados> Traslados { get; set; }
        public DbSet<Distancias> Distancias { get; set; }
        public DbSet<Localidades> Localidades { get; set; }
        public DbSet<Cargas> Cargas { get; set; }
        public DbSet<ImporteViajes> ImporteViajes { get; set; }
        public DbSet<UAT> UAT { get; set; }
        public DbSet<Entidades> Entidades { get; set; }
        public DbSet<TiposDescuentos> TiposDescuentos { get; set; }
        public DbSet<Prestamos> Prestamos { get; set; }
        public DbSet<CertificacionesGanancias> CertificacionesGanancias { get; set; }
        public DbSet<EstadosPrestamos> EstadosPrestamos { get; set; }
        public DbSet<PrestamosEstados> PrestamosEstados { get; set; }
        public DbSet<TiposLiquidaciones> TiposLiquidaciones { get; set; }
        public DbSet<OpcionesPrestamos> OpcionesPrestamos { get; set; }
        public DbSet<LogDiario> LogDiario { get; set; }
        public DbSet<ULH> ULH { get; set; }
        public DbSet<TiposDocentes> TiposDocentes { get; set; }
        public DbSet<TiposSituacionesEspeciales> TiposSituacionesEspeciales { get; set; }
        public DbSet<Personas> Personas { get; set; }
        public DbSet<Unidades> Unidades { get; set; }
        public DbSet<BuscaPersonas> BuscaPersonas { get; set; }
        public DbSet<RubrosPreguntas> RubrosPreguntas { get; set; }
        public DbSet<PreguntasFrecuentes> PreguntasFrecuentes { get; set; }
        public DbSet<Ejercicios> Ejercicios { get; set; }
        public DbSet<ComparaRenglones> ComparaRenglones { get; set; }
        public DbSet<TiposViaticos> TiposViaticos { get; set; }
        public DbSet<ViaticosCabecera> ViaticosCabecera { get; set; }
        public DbSet<TipoBancoEmvargo> TipoBancoEmvargo { get; set; }
        public DbSet<ViaticosRenglones> ViaticosRenglones { get; set; }
        public DbSet<ViaticosDocumentos> ViaticosDocumentos { get; set; }
        public DbSet<ElevacionViaticosDocumentos> ElevacionViaticosDocumentos { get; set; }
        public DbSet<TipoDocumentoViatico> TipoDocumentoViatico { get; set; }
        public DbSet<Destinos> Destinos { get; set; }
        public DbSet<TiposPagos> TiposPagos { get; set; }
        public DbSet<FuentesFinanciamiento> FuentesFinanciamiento { get; set; }
        public DbSet<TiposLiquidacionesViaticos> TiposLiquidacionesViaticos { get; set; }
        public DbSet<Categorias> Categorias { get; set; }
        public DbSet<GradosCiviles> GradosCiviles { get; set; }
        public DbSet<Perfiles> Perfiles { get; set; }
        public DbSet<PerfilesPersonas> PerfilesPersonas { get; set; }
        public DbSet<SAF> SAF { get; set; }
        public DbSet<EscalasIncapacidades> EscalasIncapacidades { get; set; }
        public DbSet<TiposLiquidacionesVarias> TiposLiquidacionesVarias { get; set; }
        public DbSet<LiquidacionesVarias> LiquidacionesVarias { get; set; }
        public DbSet<EscalasCabecera> EscalasCabecera { get; set; }
        public DbSet<EscalasDGSCabecera> EscalasDGSCabecera { get; set; }
        public DbSet<EscalasRenglones> EscalasRenglones { get; set; }
        public DbSet<EscalasDGSRenglones> EscalasDGSRenglones { get; set; }
        public DbSet<EscalasConceptos> EscalasConceptos { get; set; }
        public DbSet<TiposEventos> TiposEventos { get; set; }
        public DbSet<PersonasEventos> PersonasEventos { get; set; }
        public DbSet<PersonasVersiones> PersonasVersiones { get; set; }
        public DbSet<TiposTitulos> TiposTitulos { get; set; }
        public DbSet<PersonasTitulos> PersonasTitulos { get; set; }
        public DbSet<EscalasDestinos> EscalasDestinos { get; set; }
        public DbSet<FirmantesFrecuentes> FirmantesFrecuentes { get; set; }
        public DbSet<TiposLogin> TiposLogin { get; set; }
        public DbSet<DescuentosMensuales> DescuentosMensuales { get; set; }
        public DbSet<DocumentacionMensualCasinos> DocumentacionMensualCasinos { get; set; }
        public DbSet<SubCuentasCasinos> SubCuentasCasinos { get; set; }
        public DbSet<DescuentosMensualesRenglones> DescuentosMensualesRenglones { get; set; }
        public DbSet<DescuentosMensualesRenglonesSubcuentas> DescuentosMensualesRenglonesSubcuentas { get; set; }
        public DbSet<LiquidacionesMensuales> LiquidacionesMensuales { get; set; }
        public DbSet<TiempoMinimoGradoMaximo> TiempoMinimoGradoMaximo { get; set; }
        public DbSet<LiquidacionesULH> LiquidacionesULH { get; set; }
        public DbSet<LiquidacionesJuiciosCabecera> liquidacionesJuiciosCabecera { get; set; }
        public DbSet<LiquidacionesJuiciosRenglones> liquidacionesJuiciosRenglones { get; set; }
        public DbSet<LiquidacionesJuiciosPeriodos> liquidacionesJuiciosPeriodos { get; set; }
        public DbSet<ConceptosDescuentos> ConceptosDescuentos { get; set; }
        public DbSet<PrestamosCertificado> PrestamosCertificados { get; set; }
        public DbSet<SubMenues> SubMenues { get; set; }
        public DbSet<OpcionesMenu> OpcionesMenu { get; set; }
        public DbSet<PerfilesOpcionesMenu> PerfilesOpcionesMenu { get; set; }
        public DbSet<PrestamosPrecancelados> PrestamosPrecancelados { get; set; }
        public DbSet<RendicionViaticos> RendicionViaticos { get; set; }
        public DbSet<DocumentosDependientes> DocumentosDependientes { get; set; }
        public DbSet<ElevacionCGEViaticos> ElevacionCGEViaticos { get; set; }
        public DbSet<CircuitosControlViaticos> CircuitosControlViaticos { get; set; }
        public DbSet<SucursalesBNA> SucursalesBNA { get; set; }
        public DbSet<TiposSexo> TiposSexo { get; set; }
        public DbSet<TiposEstadosCiviles> TiposEstadosCiviles { get; set; }
        public DbSet<ConceptosHaberes> ConceptosHaberes { get; set; }
        public DbSet<PersonasConceptos> PersonasConceptos { get; set; }
        public DbSet<Familiares> Familiares { get; set; }
        public DbSet<Parentescos> Parentescos { get; set; }
        public DbSet<LiquidacionesPersonas> LiquidacionesPersonas { get; set; }
        public DbSet<LiquidacionesErrores> LiquidacionesErrores { get; set; }
        public DbSet<LiquidacionesFamiliaresCCD> LiquidacionesFamiliaresCCD { get; set; }
        public DbSet<LiquidacionesRenglones> LiquidacionesRenglones { get; set; }
        public DbSet<PersonasContratosAlquiler> PersonasContratosAlquiler { get; set; }
        public DbSet<PersonasRecibosAlquiler> PersonasRecibosAlquiler { get; set; }
        public DbSet<Avisos> Avisos { get; set; }
        public DbSet<AvisosVisto> AvisosVisto { get; set; }
        public DbSet<AvisosRenglones> AvisosRenglones { get; set; }
        public DbSet<DatosBNA> DatosBNA { get; set; }
        public DbSet<EnviosBNA> EnviosBNA { get; set; }
        public DbSet<EventosCalendario> EventosCalendario { get; set; }
        public DbSet<ColoresEventosCalendario> ColoresEventosCalendario { get; set; }
        public DbSet<Accesos> Accesos { get; set; }
        public DbSet<TiposAccesos> TiposAccesos { get; set; }
        public DbSet<Puestos> Puestos { get; set; }
        public DbSet<TipoPuesto> TipoPuesto { get; set; }
        public DbSet<PuestosCodigos> PuestosCodigos { get; set; }
        public DbSet<PersonasActualizaciones> PersonasActualizaciones { get; set; }
        public DbSet<ArmasEspecialidades> ArmasEspecialidades { get; set; }
        public DbSet<Escalafones> Escalafones { get; set; }
        public DbSet<TiposPlantas> TiposPlantas { get; set; }
        public DbSet<PresentacionesGanancias> PresentacionesGanancias { get; set; }
        public DbSet<EntidadesConcentradas> EntidadesConcentradas { get; set; }
        public DbSet<Documentos> Documentos { get; set; }
        public DbSet<DocumentosFirmas> DocumentosFirmas { get; set; }
        public DbSet<TiposDocumentos> TiposDocumentos { get; set; }
        public DbSet<TiposDocumento> TiposDocumento { get; set; }
        public DbSet<SMVM> SMVM { get; set; }

        public DbSet<TiposMovimientoInventario> TiposMovimientoInventiario { get; set; }
        public DbSet<Inventario> Inventario { get; set; }

        public DbSet<OrdenTransferencia> OrdenTransferencia { get; set; }
        public DbSet<OrdenTransferenciaRenglones> OrdenTransferenciaRenglones { get; set; }
        public DbSet<OrdenesCarga> OrdenesCarga { get; set; }
        public DbSet<OrdenesCargaRenglones> OrdenesCargaRenglones { get; set; }
        public DbSet<OrdenesRecepcion> OrdenesRecepcion { get; set; }
        public DbSet<OrdenesRecepcionRenglones> OrdenesRecepcionRenglones { get; set; }
        public DbSet<Provincias> Provincias { get; set; }
        public DbSet<Proveedores> Proveedores { get; set; }
        public DbSet<OrdenesCompra> OrdenesCompra { get; set; }
        public DbSet<OrdenesCompraRenglones> OrdenesCompraRenglones { get; set; }
        public DbSet<OrigenesIngresos> OrigenesIngresos { get; set; }
        public DbSet<Ingresos> Ingresos { get; set; }
        public DbSet<IngresosRenglones> IngresosRenglones { get; set; }
        public DbSet<IngresosDocumentos> IngresosDocumentos { get; set; }
        public DbSet<TipoDocumentoIngreso> TipoDocumentoIngreso { get; set; }
        public DbSet<EstadosCRE> EstadosCRE { get; set; }
        public DbSet<ProcesoCRERenglones> ProcesoCRERenglones { get; set; }

        public DbSet<TiposDepositos> TiposDepositos { get; set; }
        public DbSet<Depositos> Depositos { get; set; }
        public DbSet<DepositosSectores> DepositosSectores { get; set; }

        public DbSet<TiposEfectos> TiposEfectos { get; set; }
        public DbSet<GruposComodidad> GruposComodidad { get; set; }
        public DbSet<ClasificadorGastos> ClasificadorGastos { get; set; }
        public DbSet<UnidadesMedida> UnidadesMedida { get; set; }
        public DbSet<Efectos> Efectos { get; set; }
        public DbSet<Propiedades> Propiedades { get; set; }
        public DbSet<EfectosPropiedades> EfectosPropiedades { get; set; }
        public DbSet<CatalogoArgentinaCompra> CatalogoArgentinaCompra { get; set; }
        public DbSet<PersonasConceptosCancelados> PersonasConceptosCancelados { get; set; }
        public DbSet<ZonasAFIP> ZonasAFIP { get; set; }
        public DbSet<CondicionesAFIP> CondicionesAFIP { get; set; }

        /// Servicios Basicos
        /// 
        public DbSet<TiposComprobantesESIDIF> TiposComprobantesESIDIF { get; set; }
        public DbSet<ServiciosBasicos> ServiciosBasicos { get; set; }
        public DbSet<Medidores> Medidores { get; set; }
        public DbSet<ComprobantesServiciosBasicos> ComprobantesServiciosBasicos { get; set; }

        /// Contrataciones
        /// 
        public DbSet<ActosContractuales> ActosContractuales { get; set; }
        public DbSet<OrdenesCompraCabecera> OrdenesCompraCabecera { get; set; }
        public DbSet<TiposContrataciones> TiposContrataciones { get; set; }
        public DbSet<TiposOrdenesCompra> TiposOrdenesCompra { get; set; }

        /// estrutuctura Presupuestaria
        /// 
        public DbSet<Monedas> Monedas { get; set; }
        public DbSet<UbicacionesGeograficas> UbicacionesGeograficas { get; set; }
        public DbSet<Programas> Programas { get; set; }
        public DbSet<SubProgramas> SubProgramas { get; set; }
        public DbSet<Actividades> Actividades { get; set; }
        public DbSet<Obras> Obras { get; set; }
        public DbSet<Proyectos> Proyectos { get; set; }
        public DbSet<ActividadesInternas> ActividadesInternas { get; set; }
        public DbSet<EstructurasProgramaticas> EstructurasProgramaticas { get; set; }

        /// Presupuesto
        /// 
        public DbSet<EstadosSolicitudesPresupuestarias> EstadosSolicitudesPresupuestarias { get; set; }
        public DbSet<TiposSolicitudesPresupuestarias> TiposSolicitudesPresupuestarias { get; set; }
        public DbSet<SolicitudesPresupuestarias> SolicitudesPresupuestarias { get; set; }
        public DbSet<SolicitudesPresupuestariasRenglones> SolicitudesPresupuestariasRenglones { get; set; }

        /// MAE
        /// 

        public DbSet<Cursos> Cursos { get; set; }
        public DbSet<Niveles> Niveles { get; set; }
        public DbSet<Alumnos> Alumnos { get; set; }
        public DbSet<AlumnosCursos> AlumnosCursos { get; set; }
        public DbSet<ConceptosMAE> ConceptosMAE { get; set; }
        public DbSet<CuotasMAE> CuotasMAE { get; set; }
        public DbSet<CondicionesIVA> condicionesIVA { get; set; }
        public DbSet<Facturas> Facturas { get; set; }
        public DbSet<AlumnosResponsable> AlumnosResponsable { get; set; }

        public override List<IWorkSpace> GetIWorkSpaces()
        {
            return new List<IWorkSpace>();
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Personas>()
                .HasIndex(u => u.DNI);
            builder.Entity<Personas>()
                .HasIndex(u => u.Cuil);
            builder.Entity<Personas>()
                .HasIndex(u => u.NOU);
            builder.Entity<ConceptosDescuentos>()
                .HasIndex(u => u.Codigo);
            builder.Entity<ConceptosDescuentos>()
                .HasIndex(u => u.SubCodigo);
            builder.Entity<OpcionesMenu>()
                .HasIndex(u => u.Metodo);
            builder.Entity<DescuentosMensualesRenglones>()
                .HasIndex(u => u.ImporteDescontado);
            builder.Entity<DescuentosMensualesRenglones>()
                .HasIndex(u => u.ImporteCuota);
            builder.Entity<Entidades>()
                .HasIndex(u => u.CodigoCGE);
            builder.Entity<PresentacionesGanancias>()
                .HasIndex(u => u.Ejercicio);
            builder.Entity<ConceptosHaberes>()
                .HasIndex(u => u.Codigo);
            builder.Entity<ConceptosHaberes>()
                .HasIndex(u => u.SubCodigo);
            builder.Entity<ConceptosHaberes>()
                .HasIndex(u => new { u.Codigo,u.SubCodigo});
            builder.Entity<ConceptosHaberes>()
                .HasIndex(u => u.DescuentoAFIP);
            builder.Entity<ConceptosHaberes>()
                .HasIndex(u => u.ReintegroAFIP);
            builder.Entity<ConceptosHaberes>()
                .HasIndex(u => u.SACAFIP);
            builder.Entity<ConceptosHaberes>()
                .HasIndex(u => u.CargoGanancias);
            builder.Entity<ConceptosHaberes>()
                .HasIndex(u => u.RemunerativoGanancias);
            builder.Entity<ConceptosHaberes>()
                .HasIndex(u => u.Signo);
            builder.Entity<ConceptosHaberes>()
                .HasIndex(u => u.DescuentoLey);
            builder.Entity<ConceptosHaberes>()
                .HasIndex(u => u.Prioridad);
            builder.Entity<LiquidacionesMensuales>()
                .HasIndex(u => u.Periodo);
            builder.Entity<ConceptosHaberes>()
                .HasIndex(u => u.Haber);
            builder.Entity<ConceptosHaberes>()
                .HasIndex(u => u.Debe);
            builder.Entity<ConceptosHaberes>()
                .HasIndex(u => u.Exterior);
            builder.Entity<ConceptosHaberes>()
                .HasIndex(u => u.TransitoriosExterior);
            builder.Entity<Personas>()
                .HasIndex(u => u.FechaAltaProvisoria);
            builder.Entity<UAT>()
                .HasIndex(u => u.FechaHora);
            builder.Entity<UAT>()
                .HasIndex(u => u.Token);
            builder.Entity<UAT>()
                .HasIndex(u => u.TokenPersona);
            builder.Entity<Prestamos>()
                .HasIndex(u => u.Anulado);
            builder.Entity<PersonasEventos>()
                .HasIndex(u => u.ReferenciaId);
            builder.Entity<LiquidacionesRenglones>()
                .HasIndex(u => u.Importe);
            builder.Entity<DescuentosMensualesRenglones>()
                .HasIndex(u => u.LiquidacionRenglonCivilId);
            builder.Entity<DescuentosMensualesRenglones>()
                .HasIndex(u => u.LiquidacionRenglonId);
            builder.Entity<LiquidacionesRenglones>()
                .HasIndex(u => u.EnvioRenglonId);
            builder.Entity<PersonasEventos>()
                .HasIndex(u => u.Rechazado);
            builder.Entity<PersonasEventos>()
                .HasIndex(u => u.Aprobado);
            builder.Entity<PersonasEventos>()
                .HasIndex(u => u.FechaBaja);
            builder.Entity<Personas>()
                .HasIndex(u => u.DeviceIAId);
            builder.Entity<PresentacionesGanancias>()
                .HasIndex(u => u.Ejercicio);
            builder.Entity<PresentacionesGanancias>()
                .HasIndex(u => u.NumeroPresentacion);
            builder.Entity<LiquidacionesPersonas>()
                .HasIndex(u => u.Token);
            builder.Entity<PersonasEventos>()
                .HasIndex(u => u.Aprobado);
            builder.Entity<PersonasEventos>()
                .HasIndex(u => u.Rechazado);
            builder.Entity<PersonasEventos>()
                .HasIndex(u => u.FechaBaja);
            builder.Entity<DocumentosGlobales>()
                .HasIndex(u => u.Token);
            builder.Entity<PersonasConceptos>()
                .HasIndex(u => u.FechaBaja);
            builder.Entity<PersonasConceptos>()
                .HasIndex(u => u.Autorizado);
            builder.Entity<PersonasConceptos>()
                .HasIndex(u => u.Rechazado);
            builder.Entity<Personas>()
                .HasIndex(u => u.QuiebraDesde);
            builder.Entity<ConceptosHaberes>()
                .HasIndex(u => u.GIT);
            builder.Entity<Personas>()
                .HasIndex(u => u.QuiebraHasta);
            builder.Entity<Prestamos>()
                .HasIndex(u => u.NumeroConvenioEntidad);
            builder.Entity<Personas>()
                .HasIndex(u => u.Baja);
            builder.Entity<Entidades>()
                .HasIndex(u => u.PorcentajeDisponible);
            builder.Entity<EscalasAlquileres>()
                .HasIndex(u => u.Desde);
            builder.Entity<EscalasAlquileres>()
                .HasIndex(u => u.Hasta);
            base.OnModelCreating(builder);
        }
    }
}