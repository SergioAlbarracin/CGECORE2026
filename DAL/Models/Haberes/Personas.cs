using DAL.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;

namespace DAL.Models
{
    public class TiposDocentes
    {
        public int Id { get; set; }
        public int Codigo { get; set; }
        public string Nombre { get; set; }
    }
    public class MRecuperaPasswordDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int DNI { get; set; }
    }

    public class TiposDocentesCargo
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
        public class DatosBNA
    {
        public int Id { get; set; }
        public string Calle { get; set; }
        public string Sigla { get; set; }
        public string Numero { get; set; }
        public string CodigoPostal { get; set; }
        public string Localidad { get; set; }
        public string Provincia { get; set; }
        public string CUIT { get; set; }
        public string telefono { get; set; }
        public string FAX { get; set; }
        public string Sucursal { get; set; }
        public string CBU { get; set; }
        public string Convenio { get; set; }
        public string Entidad { get; set; }
        public string NombreOrganismo { get; set; }
        public string NombreDependencia { get; set; }
        public string URLReportes { get; set; }
        public string UsuarioReportes { get; set; }
        public string CredencialReportes { get; set; }
        public string ConvenioTR { get; set; }
        public string CBUEmbargos { get; set; }
        public string ConvnioEmvargos { get; set; }
        public string CBUTesoreria { get; set; }
        public string ConvnioTesoreria { get; set; }
        public string LineaWP { get; set; }
        public string TokenWP { get; set; }
        public string LineaWateo { get; set; }
        public string TokenMateo { get; set; }
        public bool AsistenteIAHumano { get; set; }
    }

    public class PersonasConfidencialidad
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public DateTime FechaHora { get; set; }
        public byte[] Firma { get; set; }
    }
    public class EnviosBNA
    {
        public int Id { get; set; }
        public string Denominacion { get; set; }
        public DateTime? FechaCompensacion { get; set; }
        public DateTime? FechaCompensacionEM { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime FechaEM { get; set; }
        public DateTime? FechaBaja { get; set; }
        public byte[] Binario { get; set; }
        public byte[] BinarioGT2 { get; set; }
        public byte[] BinarioGT3 { get; set; }
        public byte[] BinarioGT4 { get; set; }
        public byte[] BinarioGT5 { get; set; }
        public byte[] BinarioGT6 { get; set; }
        public byte[] BinarioGT7 { get; set; }
        public byte[] BinarioTR { get; set; }
        public virtual LiquidacionesMensuales Liquidacion { get; set; }
        public virtual ViaticosCabecera Viaticos { get; set; }
        public virtual TiposEnvios Tipo { get; set; }
        public byte[] BinarioBajas { get; set; }
        public byte[] BinarioAltas { get; set; }
        public DateTime? FechaInicioTR { get; set; }
        public DateTime? FechaFinalTR { get; set; }
        public DateTime? FechaPagoGT { get; set; }
        public DateTime? FechaPagoEM { get; set; }
        public string NumerosSIDIF { get; set; }
        public string NumerosSIDIFEM { get; set; }
        public virtual Personas Responsable { get; set; }
        public string Observaciones { get; set; }
        public int CantidadGT { get; set; }
        public int CantidadGT2 { get; set; }
        public int CantidadGT3 { get; set; }
        public int CantidadGT4 { get; set; }
        public int CantidadGT5 { get; set; }
        public int CantidadGT6 { get; set; }
        public int CantidadGT7 { get; set; }
        public int CantidadTR { get; set; }
        public decimal ImporteGT { get; set; }
        public decimal ImporteGT2 { get; set; }
        public decimal ImporteGT3 { get; set; }
        public decimal ImporteGT4 { get; set; }
        public decimal ImporteGT5 { get; set; }
        public decimal ImporteGT6 { get; set; }
        public decimal ImporteGT7 { get; set; }
        public decimal ImporteTR { get; set; }
        public string HashQR { get; set; }
        public byte[] QR { get; set; }
        public DateTime? FechaAnulado { get; set; }
        public virtual Personas PersonaAnulado { get; set; }
        public byte[] BinarioEmbargos { get; set; }
        public int CantidadEM { get; set; }
        public decimal ImporteEM { get; set; }
        public DateTime? FechaEnviado { get; set; }
        public DateTime? FechaRendido { get; set; }
        public virtual Personas EnviadoPor { get; set; }
        public virtual Personas RendidaPor { get; set; }
    }

    public class EnviosRenglonesDTO
    {
        public Int64 Id { get; set; }
        public string CBU { get; set; }
        public string CuentaBNA { get; set; }
        public Int64 PersonaId { get; set; }
        public decimal Importe { get; set; }
        public decimal Ganancias { get; set; }
        public decimal ReintegroGanancias { get; set; }
        public string Cuil { get; set; }
        public Int64 DNI { get; set; }
        public bool DevolverEmbargo { get; set; }
        public decimal Calde { get; set; }
    }
    public class EnviosBNARenglones
    {
        public int Id { get; set; }
        public virtual EnviosBNA Cabecera { get; set; }
        public virtual Personas Persona { get; set; }
        public string CBU { get; set; }
        public string NumeroCuentaBNA { get; set; }
        public virtual SucursalesBNA Sucursal { get; set; }
        public decimal Importe { get; set; }
        public virtual Personas PagadoResponsable { get; set; }
        public virtual DateTime? FechaPagado { get; set; }
        public virtual Personas RechazadoResponsable { get; set; }
        public virtual DateTime? FechaRechazado { get; set; }
        public virtual Personas ReenviadoResponsable { get; set; }
        public virtual DateTime? FechaReenviado { get; set; }
        public virtual EnviosBNARenglones ReenvioDe { get; set; }
        public virtual PersonasEmbargos Embargo { get; set; }
        public virtual LiquidacionesRenglones LiquidacionRenglon { get; set; }
        public bool Haberes { get; set; }
        public bool Embargos { get; set; }
        public bool Devuelto { get; set; }
    }
    public class TiposEnvios
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public bool AtadoLiquidacion { get; set; }
        public bool Individual { get; set; }
        public bool CambioSucursal { get; set; }
        public bool Reenvio { get; set; }
        public bool Haberes { get; set; }
        public bool Embargos { get; set; }
        public bool Tesoreria { get; set; }
        public bool Seleccionable { get; set; }

    }
    public class EnviosBNADTO
    {
        public int Id { get; set; }
        public string Denominacion { get; set; }
        public int CantidadGT { get; set; }
        public decimal ImporteGT { get; set; }
        public int CantidadTR { get; set; }
        public decimal ImporteTR { get; set; }
        public DateTime? FechaCompensacion { get; set; }
        public DateTime Fecha { get; set; }
        public int LiquidacionId { get; set; }
        public int ViaticoId { get; set; }
        public bool Altas { get; set; }
        public bool Bajas { get; set; }
        public int EstadoId { get; set; }
        public string Estado { get; set; }
    }
    public class UsuariosDTO
    {
        public Int64 Id { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string DNI { get; set; }
        public string CodigoUnidad { get; set; }
        public string GradoAbreviatura { get; set; }
        public string eMail { get; set; }
        public string NOU { get; set; }
        public bool EsAdministrador { get; set; }
        public int TokenPersona { get; set; }
        public int TokenUltimoPrestamo { get; set; }
        public bool PermiteLiquidar { get; set; }
        public Int64 PersonaId { get; set; }
    }
    public class AdelantosDTO
    {
        public Int64 Id { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string DNI { get; set; }
        public string CodigoUnidad { get; set; }
        public string GradoAbreviatura { get; set; }
        public string Observaciones { get; set; }
        public string NOU { get; set; }
        public decimal Importe { get; set; }
    }
    public class GestionCCDDTO
    {
        public Int64 LiquidacionId { get; set; }
        public int CETId { get; set; }
        public int NumeroProceso { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public int Id { get; set; }
        public string DNI { get; set; }
        public string Origen { get; set; }
        public string GradoAbreviatura { get; set; }
        public string Destino { get; set; }
        public string NOU { get; set; }
        public int Km { get; set; }
        public bool PermiteEditar { get; set; }
        public string Estado { get; set; }
        public int EstadoId { get; set; }
        public int NumeroCertificado { get; set; }
        public int PersonasCCD { get; set; }
        public string PersonasCET { get; set; }
        public bool Bloqueado { get; set; }
        public bool ConPDF { get; set; }
    }

    public class LegajosDTO
    {
        public Int64 Id { get; set; }
        public string Categoria { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string DNI { get; set; }
        public string UltimaActualizacionDDJJ { get; set; }
        public string NOU { get; set; }
        public string Unidad { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string Provisoria { get; set; }
        public int EstadoAltaId { get; set; }
        public string EstadoAlta { get; set; }
        public int EstadoProvisoriaId { get; set; }
        public string EstadoProvisoria { get; set; }
        public bool PermiteEditar { get; set; }
        public int CantidadCCD { get; set; }
        public DateTime? FechaAltaProvisoria { get; set; }
        public string Baja { get; set; }
        public decimal MontoDesde { get; set; }
        public decimal MontoHasta { get; set; }
        public bool PermiteLiquidar { get; set; }
        public bool NivelEjercito { get; set; }
    }
    public class ReporteConceptosDTO
    {
        public Int64 Id { get; set; }
        public string Categoria { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string DNI { get; set; }
        public string NOU { get; set; }
        public string Unidad { get; set; }
        public int Codigo { get; set; }
        public string SubCodigo { get; set; }
        public string NombreConcepto { get; set; }
        public decimal Importe { get; set; }
        public string DesdeOrigen { get; set; }
        public string HastaOrigen { get; set; }
    }
    public class LegajosExteriorDTO
    {
        public Int64 Id { get; set; }
        public Int64 PersonaId { get; set; }
        public string Categoria { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string DNI { get; set; }
        public string NOU { get; set; }
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public DateTime? DesdeME { get; set; }
        public DateTime? HastaME { get; set; }
        public string Pais { get; set; }
        public decimal Porcentaje { get; set; }
    }
    public class CertificadosEfectivizacionTrasladoDTO
    {
        public int Id { get; set; }
        public string Categoria { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string DNI { get; set; }
        public string NOU { get; set; }
        public DateTime Fecha { get; set; }
        public string Liquidacion { get; set; }
        public bool ConPDF { get; set; }
        public string Estado { get; set; }
        public int EstadoId { get; set; }
        public int NumeroCertificado { get; set; }
        public int PersonasCCD { get; set; }
        public string PersonasCET { get; set; }
        public string EnviadoCGE { get; set; }  
        public int NumeroProceso { get; set; }
        public string Unidad { get; set; }
    }
    public class CertificadoEfectivizacionTrasladoCargaDTO
    {
        public int Id { get; set; }
        public string VehiculoInscripto { get; set; }
        public Int64 LiquidacionId { get; set; }
        public virtual List<CertificadoEfectivizacionTrasladoFamiliaresDTO> Familiares { get; set; }
    }

    public class CertificadoEfectivizacionTrasladoFamiliaresDTO
    {
        public int Id { get; set; }
        public bool Incluir { get; set; }
        public string Parentesco { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string DNI { get; set; }
    }
    public class PersonasConceptos
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public virtual ConceptosHaberes Conceptos { get; set; }
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public DateTime? DesdeOrigen { get; set; }
        public DateTime? HastaOrigen { get; set; }
        public DateTime? CargaMasiva { get; set; }
        public decimal Valor { get; set; }
        public decimal PorcentajeSaldo { get; set; }
        public string Observaciones { get; set; }
        public virtual Personas UsuarioActualizador { get; set; }
        public DateTime FechaHoraActualizacion { get; set; }
        public DateTime? FechaBaja { get; set; }
        public bool Anulaconcepto { get; set; }
        public virtual NovedadesMasivas Masiva { get; set; }
        public virtual Personas UsuarioAutorizador { get; set; }
        public DateTime? Autorizado { get; set; }
        public DateTime? Rechazado { get; set; }
        public string ObservacionesRechazo { get; set; }
        public byte[] DocumentacionRespaldatoria { get; set; }
        public byte[] DocumentacionRespaldatoriaRechazo { get; set; }
        public virtual LiquidacionesMensuales Liquidacion { get; set; }
    }

    public class PersonasActualizaciones
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public virtual LiquidacionesMensuales Liquidacion { get; set; }
        public DateTime FechaHora { get; set; }
        public string Campo { get; set; }
        public virtual Personas UsuarioActualizador {get;set;}
        public virtual Personas UsuarioAprobador { get; set; }
        public DateTime Aprobado { get; set; }
        public DateTime Rechazado { get; set; }
        public string MotivoRechazo { get; set; }
        public byte[] BinarioJustificacion { get; set; }
    }    
    public class NovedadesPersonasDTO
    {
        public int Id { get; set; }
        public int IdEvento { get; set; }
        public string Liquidacion { get; set; }
        public string Grado { get; set; }
        public string Unidad { get; set; }
        public string DNI { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Desde { get; set; }
        public string Hasta { get; set; }
        public decimal Valor { get; set; }
        public string Concepto { get; set; }
        public int EstadoId { get; set; }
        public string Estado { get; set; }
        public bool ConDocumentacion { get; set; }
        public bool PermiteEditar { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class HaberesSemetreDTO
    {
        public int LiquidacionId { get; set; }
        public Int64 PersonaId { get; set; }
        public decimal Bruto { get; set; }
    }
    public class ConceptosHaberes
    {
        public int Id { get; set; }
        public string Abreviatura { get; set; }
        public string Nombre { get; set; }
        public int Codigo { get; set; }
        public string SubCodigo { get; set; }
        public int Signo { get; set; }
        public int Prioridad { get; set; }
        public virtual TiposConceptos Tipo { get; set; }
        public virtual Categorias CategoriaReferencia { get; set; }
        public virtual ConceptosHaberes DependeDe { get; set; }
        public bool RemunerativoGanancias { get; set; }
        public string TituloDescuentos { get; set; }
        public bool CargoGanancias { get; set; }
        public float PorcentajeFijo { get; set; }
        public float PorcentajeAsignacionBasica { get; set; }
        public float PorcentajeRemunerativo { get; set; }
        public decimal SumaFija { get; set; }
        public float ValorHora{ get; set; }
        public decimal Tope { get; set; }
        public bool Remunerativo { get; set; }
        public bool ReciboAparte { get; set; }
        public int PeriodoInicioReciboAparte { get; set; }
        public bool Calculo1305 { get; set; }
        public bool Eventual { get; set; }
        public bool Debe { get; set; }
        public bool Haber { get; set; }
        public bool DescuentoLey { get; set; }
        public bool RemunerativoSindicatos { get; set; }
        public bool DescuentoAFIP { get; set; }
        public bool ReintegroAFIP { get; set; }
        public bool SACAFIP { get; set; }
        public bool SAC { get; set; }
        public bool NovedadesPersonas { get; set; }
        public bool CancelablePersona { get; set; }
        public bool ContribucionPatronal { get; set; }
        public bool GIT { get; set; }
        public string Mail { get; set; }
        public virtual Entidades Entidad { get; set; }
        public virtual ClasificadorGastos ClasificadorGastos { get; set; }
        public virtual ClasificadorGastos ClasificadorGastosSAC { get; set; }
        public virtual ClasificadorGastos ClasificadorGastosTemporario { get; set; }
        public virtual ClasificadorGastos ClasificadorGastosContratado { get; set; }
        public virtual Parentescos TipoFamiliar { get; set; }
        public bool NoProporcionalBaja { get; set; }
        public bool TransitoriosExterior { get; set; }
        public bool RemunerativoCivil { get; set; }
        public bool RemunerativoDocente { get; set; }
        public bool RemunerativoClero { get; set; }
        public bool RemunerativoMilitar { get; set; }
        public bool RemunerativoOSCivil { get; set; }
        public bool RemunerativoOSDocente { get; set; }
        public bool RemunerativoOSClero { get; set; }
        public bool RemunerativoOSMilitar { get; set; }
        public bool CALDE { get; set; }
        public bool OtrosExterior { get; set; }
        public string TipoSIRHU { get; set; }
        public bool Exterior { get; set; }
        public bool Prorrateable { get; set; }
    }
    public class PersonasBinarios
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public virtual TiposBinariosPersonas Tipo { get; set; }
        public string Descripcion { get; set; }
        public string NombreArchivo { get; set; }
        public DateTime FechaHora { get; set; }
        public byte[] Binario { get; set; }
    }
    public class PersonasBinariosDTO
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public string Descripcion { get; set; }
        public int EstadoId { get; set; }
        public string Estado { get; set; }
    }

    public class TiposBinariosPersonas
    {
        public int Id { get; set; }
        public String Nombre { get; set; }
        public bool Obligatorio { get; set; }

    }
    public class TiposConceptos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public bool Escala { get; set; }
        public bool Valor { get; set; }
        public bool SumaFija { get; set; }
        public bool PorcentajeEscala { get; set; }
        public bool PorcentajeFijoEscala { get; set; }
        public bool PorcentajeFijoBruto { get; set; }
        public bool PorcentajeFijoRemunerativo { get; set; }
        public bool SumaFijaConcepto { get; set; }
        public bool ColumnaHaberes { get; set; }
        public bool ColumnaDescuentos { get; set; }
        public bool Obligatorio { get; set; }
        public bool CalculoCodigo { get; set; }
    }
    public class GradosCiviles
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }

    public class EstadoPersona
    {
        public Personas Persona { get; set; }
        public List<PersonasConceptos> Conceptos { get; set; }
        public List<Familiares> Familiares { get; set; }
    }
    public class NivelEstudios
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

    }
    public class Personas
    {
        public Int64 Id { get; set; }
        public Int64 CivilId { get; set; }
        public bool RecibosGenerales { get; set; }
        public bool PermiteAnexo1 { get; set; }
        public DateTime? Consentimiento { get; set; }
        public virtual TiposDocentes TipoDocente { get; set; }
        public byte[] FotoDNI { get; set; }
        public string NumeroTramiteDNI { get; set; }
        public string EjemplarDNI { get; set; }
        public DateTime? EmisionDNI { get; set; }
        public Int64 LegajoId { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Grado { get; set; }
        public DateTime? QuiebraDesde { get; set; }
        public DateTime? QuiebraHasta {  get; set; }
        public string DeviceIAId { get; set; }
        public string GradoAbreviatura { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Destino { get; set; }
        public string TipoPersonal { get; set; }
        public byte[] Foto { get; set; }
        public string Celular { get; set; }
        public string Telefono { get; set; }
        public Int64 DNI { get; set; }
        public string Email { get; set; }
        public string LugarCobro { get; set; }
        public string LatitudCobro { get; set; }
        public string LongitudCobro { get; set; }
        public string DomicilioCobro { get; set; }
        public string Whatsapp { get; set; }
        public int CantidadHorasDocente { get; set; }
        public string Password { get; set; }
        public DateTime? InicioMateo { get; set; }
        public virtual CondicionesAFIP CondicionAFIP { get; set; }
        public bool EnMicPersonas20 { get; set; }
        public virtual Categorias Categoria { get; set; }
        public virtual GradosCiviles GradoCivil { get; set; }
        public virtual Unidades Unidad { get; set; }
        public virtual Perfiles PerfilMAE { get; set; }
        public virtual Perfiles PerfilCF3 { get; set; }
        public virtual Perfiles PerfilSGB { get; set; }
        public string CBU { get; set; }
        public virtual Entidades Entidad { get; set; }
        public string GoogleAutenticator {  get; set; }
        public string Cuil { get; set; }
        public bool EsAdministrador { get; set; }
        public string CuentaBNA { get; set; }
        public Int32 NOU { get; set; }
        public virtual SucursalesBNA SucursalBNA { get; set; }
        public int Escalafon { get; set; }
        public virtual Personas UsuarioActualizador { get; set; }
        public virtual Perfiles Perfil { get; set; }
        public virtual Perfiles PerfilSAF { get; set; }
        public DateTime FechaHoraActualizacion { get; set; }
        public DateTime FechaIngreso { get; set; }
        public int AnosExtras { get; set; }
        public int MesesExtras { get; set; }
        public int AnosDescuento { get; set; }
        public int MesesDescuento { get; set; }
        public DateTime? Baja { get; set; }
        public DateTime? FechaReincorporacion { get; set; }
        public virtual TiposTareas TipoTarea { get; set; }
        public virtual TiposLogin TipoLogin { get; set; }
        public int Antiguedad { get; set; }
        public virtual TiposDocumento TipoDocumento { get; set; }
        public virtual TiposSexo Sexo { get; set; }
        public virtual TiposEstadosCiviles EstadoCivil { get; set; }
        public virtual ArmasEspecialidades ArmaEspecialidad { get; set; }
        public virtual NivelEstudios NivelEstudio { get; set; }
        public DateTime? UltimaActualizacionDDJJ { get; set; }
        public string TituloAlcanzado { get; set; }
        public string NumeroObraSocial { get; set; }
        public string Calle { get; set; }
        public int CantidadPersonasCCD { get; set; }
        public string Numero { get; set; }
        public string CodigoPostal { get; set; }
        public string Localidad { get; set; }
        public string TokenRecupero { get; set; }
        public virtual Provincias Provincia { get; set; }
        public string FAX { get; set; }
        public string NumerosFichaSeguros { get; set; }
        public DateTime? FechaAltaProvisoria { get; set; }
        public DateTime? FechaProvisoriaIntermedia { get; set; }
        public string NumeroTarjetaDebito { get; set; }
        public decimal PorcentajeZonaEspecifico { get; set; }
        public int NumeroFichaSeguro { get; set; }
        public virtual TiposPlantas Planta { get; set; }
        public virtual DependenciasULH Dependencia { get; set; }
        public DateTime? DocumentacionCompleta { get; set; }
        public virtual LiquidacionesMensuales LiquidacionAlta { get; set; }
        public bool SituacionEspecial { get; set; }
        public virtual TiposSituacionesEspeciales TipoSituacionEspecial { get; set; }
        public int Token { get; set; }
        public virtual Entidades EntidadToken { get; set; }
        public DateTime? TokenExpira { get; set; }
        public DateTime? BajaRetiro { get; set; }
        public DateTime? BajaReal { get; set; }
        public DateTime? FechaUltimoAscenso { get; set; }
        public DateTime? FechaEgreso { get; set; }
        public decimal PorcentajeLiquidacion { get; set; }
        public virtual TiposBajas TipoBaja { get; set; }
        public string NumeroAfiliado { get; set; }
        public string DescripcionEvento { get; set; }
        public DateTime? FechaBajaActualizada { get; set; }
        public bool DocenteJubilado { get; set; }
        public bool CadenaMandos { get; set; }
        public DateTime? DesdeAntartico { get; set;}
        public DateTime? HastaAntartico { get; set; }
        public DateTime? DesdeBeneficioLey20965 { get; set; }
        public DateTime? HastaBeneficioLey20965 { get; set; }
        public string NumeroResolucionAntartico { get; set; }
        public DateTime? LicenciaDesde { get; set; }
        public DateTime? LicenciaHasta { get; set; }
        public DateTime? DisponibilidadDesde { get; set; }
        public DateTime? DisponibidadHasta { get; set; }
        public DateTime? PasivadDesde { get; set; }
        public DateTime? PasivaHasta { get; set; }
        public DateTime? ComisionDesde { get; set; }
        public DateTime? ComisionHasta { get; set; }
        public string ObtenerImageSrc()
        {
            return ImagesService.ObtenerImgSrc(Foto);
        }
        public void CambiarImagen(byte[] bytes)
        {
            Foto = bytes;
        }
        public bool PagarSACUltimaLiquidacion { get; set; }
        public string Device { get; set; }
        public virtual CondicionesIVA CondicionIVA { get; set; }
        public string CUIT { get; set; }
        public bool NivelEjercito { get; set; }
        public string DeviceEnrolado { get; set; }
        public virtual TiposDocentesCargo TipoDocenteCargo { get; set; }
        public virtual List<PersonasExterior> Exterior { get; set; }
        public string NumeroResolucionBaja { get; set; }
        public bool Articulo62 { get; set; }
        public bool EximeSeguros { get; set; }
        public string NumeroResolucionArticulo62 { get; set; }
        public DateTime DesdeArticulo62 { get; set; }
        public DateTime HastaArticulo62 { get; set; }
        public decimal PorcentajeZonaIntegrada { get; set; }
        public bool CorrespondeZonaIntegrada { get; set; }
        public DateTime? DesdeZonaEspecifica { get; set; }
        public DateTime? HastaZonaEspecifica { get; set; }
        public string EstadoDevice()
        {
            if (Device == null)
            {
                return "Sin Ingreso a la App";
            }
            else
            {
                if (DeviceEnrolado == null)
                {
                    return "Sin Enrolar";
                }
                else
                {
                    if (Device != DeviceEnrolado)
                    {
                        return "Desactualizado";
                    }
                    else
                    {
                        return "Enrolado";
                    }
                }
            }
        }

        public int EstadoDeviceId()
        {
            if (Device == null)
            {
                return 1;
            }
            else
            {
                if (DeviceEnrolado == null)
                {
                    return 2;
                }
                else
                {
                    if (Device == DeviceEnrolado)
                    {
                        return 3;
                    }
                    else
                    {
                        return 4;
                    }
                }
            }
        }
        public string EstadoAlta()
        {
            if (DocumentacionCompleta == null)
            {
                return "Falta Documentacion";
            }
            else
            {
                return "Documentacion Completa";
            }
        }
        public int EstadoAltaId()
        {
            if (DocumentacionCompleta == null)
            {
                return 1;
            }
            else
            {
                return 2;
            }
        }

    }
    public class TiposEventos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }

    public class TiposTitulos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string CodigoSIRHU { get; set; }
    }
    public class PersonasTitulos
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public virtual TiposTitulos TipoTitulo { get; set; }
        public string TituloObtenido { get; set; }
        public string Instituto { get; set; }
        public DateTime? Fecha { get; set; }
        public DateTime? FechaBaja { get; set; }
    }
    public class PersonasEventos
    {
        public int Id { get; set; }
        public virtual TiposEventos Tipo { get; set; }
        public virtual Personas Persona { get; set; }
        public string Descripcion { get; set; }
        public byte[] DocumentoRespaldatorio { get; set; }
        public DateTime FechaHora { get; set; }
        public virtual Personas Usuario { get; set; }
        public virtual Personas UsuarioAprobador { get; set; }
        public DateTime? Aprobado { get; set; }
        public DateTime? Rechazado { get; set; }
        public DateTime? FechaBaja { get; set; }
        public string MotivoRechazo { get; set; }
        public byte[] DocumentoRespaldatorioRechazo { get; set; }
        public virtual Familiares FamiliarNuevo { get; set; }
        public DateTime? AvisadoULH { get; set; }
        public virtual Familiares FamiliarAnterior { get; set; }
        public virtual PersonasConceptos ConceptoNuevo { get; set; }
        public virtual PersonasConceptos ConceptoAnterior { get; set; }
        public virtual PersonasVersiones PersonaNuevo { get; set; }
        public virtual PersonasVersiones PersonaAnterior { get; set; }
        public string IP { get; set; }
        public virtual LiquidacionesMensuales Liquidacion { get; set; }
        public bool Autorizable { get; set; }
        public int ReferenciaId { get; set; }
        public int EstadoId()
        {
            if (Aprobado != null)
            {
                if (Rechazado!=null)
                {
                    if (Rechazado>Aprobado)
                    {
                        return 3;
                    }
                }
                return 2;
            }
            else if(Rechazado!=null)
            {
                return 3;
            }
            else 
            {
                return 1;
            }
        }
        public string Estado()
        {
            if (Aprobado != null)
            {
                if (Rechazado != null)
                {
                    if (Rechazado > Aprobado)
                    {
                        return "Rechazado - "+MotivoRechazo;
                    }
                }
                return "Aprobado";
            }
            else if (Rechazado != null)
            {
                return "Rechazado - "+MotivoRechazo;
            }
            else
            {
                return "Sin Evaluar";
            }
        }
    }


    public class PersonasEventosDTO
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public string Descripcion { get; set; }
        public string Aprobador { get; set; }
        public string FechaHora { get; set; }
        public string Estado { get; set; }
        public string Solicitante { get; set; }
        public bool ConDocumento { get; set; }
        public bool PermiteEditar { get; set; }
    }
    public class PersonasDocumentosDTO
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public string Descripcion { get; set; }
        public string FechaHora { get; set; }
        public bool ConDocumento { get; set; }
    }
    public class PersonasVersiones
    {
        public Int64 Id { get; set; }
        public virtual Personas Persona { get; set; }
        public virtual TiposDocentes TipoDocente { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public byte[] Foto { get; set; }
        public string Celular { get; set; }
        public string Telefono { get; set; }
        public Int64 DNI { get; set; }
        public string Email { get; set; }
        public int CantidadHorasDocente { get; set; }
        public virtual CondicionesAFIP CondicionAFIP { get; set; }
        public virtual Categorias Categoria { get; set; }
        public virtual GradosCiviles GradoCivil { get; set; }
        public virtual Unidades Unidad { get; set; }
        public string CBU { get; set; }
        public string Cuil { get; set; }
        public string CuentaBNA { get; set; }
        public Int32 NOU { get; set; }
        public virtual SucursalesBNA SucursalBNA { get; set; }
        public int Escalafon { get; set; }
        public virtual Personas UsuarioActualizador { get; set; }
        public DateTime FechaHoraActualizacion { get; set; }
        public DateTime FechaIngreso { get; set; }
        public int AnosExtras { get; set; }
        public int MesesExtras { get; set; }
        public int AnosDescuento { get; set; }
        public int MesesDescuento { get; set; }
        public DateTime? Baja { get; set; }
        public int Antiguedad { get; set; }
        public virtual TiposDocumento TipoDocumento { get; set; }
        public virtual TiposSexo Sexo { get; set; }
        public virtual TiposEstadosCiviles EstadoCivil { get; set; }
        public virtual ArmasEspecialidades ArmaEspecialidad { get; set; }
        public string NumeroObraSocial { get; set; }
        public string Calle { get; set; }
        public int CantidadPersonasCCD { get; set; }
        public string Numero { get; set; }
        public string CodigoPostal { get; set; }
        public string Localidad { get; set; }
        public virtual Provincias Provincia { get; set; }
        public string FAX { get; set; }
        public string NumerosFichaSeguros { get; set; }
        public string NumeroTarjetaDebito { get; set; }
        public decimal PorcentajeZonaEspecifico { get; set; }
        public int NumeroFichaSeguro { get; set; }
        public virtual TiposPlantas Planta { get; set; }
        public virtual DependenciasULH Dependencia { get; set; }
        public bool Quiebra { get; set; }
        public bool SituacionEspecial { get; set; }
        public virtual TiposSituacionesEspeciales TipoSituacionEspecial { get; set; }
        public DateTime? BajaRetiro { get; set; }
        public DateTime? BajaReal { get; set; }
        public DateTime? FechaEgreso { get; set; }
        public DateTime? FechaUltimoAscenso { get; set; }
        public DateTime? FechaReincorporacion { get; set; }
        public decimal PorcentajeLiquidacion { get; set; }
        public virtual TiposBajas TipoBaja { get; set; }
        public string NumeroAfiliado { get; set; }
        public string DescripcionEvento { get; set; }
    }


    public class LogDiario
    {
        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
    }
    public class CondicionesAFIP
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }

    public class TiposBajas
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string CodigoIAF { get; set; }
        public bool Calcula10A { get; set; }
    }
    public class TiposGastosRepresentacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string CodigoIAF { get; set; }
        public bool Calcula10A { get; set; }
    }
    public class TiposAnexo1
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class Anexo1
    {
        public int Id { get; set; }
        public virtual TiposAnexo1 Tipo { get; set; }
        public virtual Personas Solicitante {get;set;}
        public int DNI { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Email { get; set; }
        public string Celular { get; set; }
        public DateTime? FechaHora { get; set; }
        public virtual Personas JSAFFirmante { get; set; }
        public DateTime? FirmadoJSAF { get; set; }
        public DateTime? Baja { get; set; }
        public virtual Personas Autorizador { get; set; }
        public DateTime? Autorizado { get; set; }
    }
    public class Anexo1Items
    {
        public int Id { get; set; }
        public virtual Anexo1 Cabecera { get; set; }
        public virtual ItemsAnexo1 Item { get; set; }
    }
    public class ItemsAnexo1
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public virtual Modulos Sistema {get;set;}
        public virtual Perfiles Perfil { get; set; }
    }
    public class PersonasExterior
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public DateTime? HastaGanancias { get; set; }
        public DateTime? IniciaHaberesMonedaExtranjera { get; set; }
        public DateTime? FinalizaHaberesMonedaExtranjera { get; set; }
        public decimal PorcentajeMonedaExtranjera { get; set; }
        public DateTime? FechaBaja { get; set; }
        public virtual Paises Pais { get; set; }
        public string NumeroResolucion { get; set; }
        public virtual TipoPais TipoPais {get;set;}
        public virtual DestinosSalariosFamiliares Destino { get; set; }
        public virtual TiposGastosRepresentacion GastosRepresentacion { get; set; }
        public virtual Categorias CategoriaExterior { get; set; }
        public int Conyuge { get; set; }
        public int Hijo { get; set; }
        public int HijoDiscapacitado { get; set; }
        public int FamiliaNumerosa { get; set; }
        public int EscolaridadPreliminar { get; set; }
        public int EscolaridadPrimaria { get; set; }
        public int EscolaridadMediaSuperior { get; set; }
        public int AyudaEscolar { get; set; }
        public int Matrimonio { get; set; }
        public int Prenatal { get; set; }
        public int Nacimiento { get; set; }
        public int Adopcion { get; set; }
        public virtual Monedas MonedaSueldoPais { get; set; }
        public bool NoLiquidaCALDE { get; set; }
        public bool NoLiquidaExterior { get; set; }
    }
    public class Paises
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class DependenciasULH
    {
        public int Id { get; set; }
        public virtual ULH ULH { get; set; }
        public string Nombre { get; set; }
        public bool UnidadPrincipal { get; set; }
        public DateTime? FechaBaja { get; set; }
    }

    public class TiposEstadosCiviles
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string CodigoBNA { get; set; }
        public string CodigoSIRHU { get; set; }
    }
    public class TiposSexo
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string CodigoBNA { get; set; }
        public string CodigoSIRHU { get; set; }
    }
    public class TiposDocumento
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string CodigoBNA { get; set; }
        public int CodigoIOSFA { get; set; }
        public int CodigoIAF { get; set; }
        public string CodigoBNATR { get; set; }
    }
    public class TiposLogin
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class ArmasEspecialidades
    {
        public int Id { get; set; }
        public string Abreviatura { get; set; }
        public string Nombre { get; set; }
        public string CodigoIAFOficiales { get; set; }
        public string CodigoIAFSuboficiales { get; set; }
        public virtual ConceptosHaberes ComisionArma { get; set; }
        public bool CuerpoComando { get; set; }
        public bool CuerpoProfesional { get; set; }
    }
    public class Categorias
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Abreviatura { get; set; }
        public double PorcentajeViatico { get; set; }
        public virtual Escalafones Escalafon { get; set; }
        public bool AltaProvisoria { get; set; }
        public bool DtoSumaFija { get; set; }
        public int CodigoCGE { get; set; }
        public int CodigoIAF { get; set; }
        public bool PermitePrestamos { get; set; }
        public bool LiquidaHaberes { get; set; }
        public int GradoCivil { get; set; }
        public int NivelCivil { get; set; }
        public bool Soldado { get; set; }
        public bool Aspirante { get; set; }
        public bool Cadete { get; set; }
        public bool Oficial { get; set; }
        public bool Suboficial { get; set; }
        public bool Clero { get; set; }
        public bool AspiranteCadeteSAC { get; set; }
        public decimal PorcentajeConceptosHaber { get; set; }
        public decimal PorcentajeFuncionDiferenciadaDocente { get; set; }
        public int CantidadHorasCatedra { get; set; }
        public decimal PorcentajeArt62 { get; set; }
        public string CodigoSIRHU { get; set; }
        public string NumeroSIRHU { get; set; }
        public decimal SituacionFallecimiento { get; set; }
        public decimal SituacionInutilizacion { get; set; }
        public int DiasRefrigerios {  get; set; }
    }
    public class Escalafones
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Abreviatura { get; set; }
        public virtual TiposPersonal Tipo { get; set; }
        public bool Militar { get; set; }
        public bool Civil { get; set; }
        public bool Docente { get; set; }
        public bool Permanente { get; set; }
        public bool Temporal { get; set; }
        public bool Contratado { get; set; }
        public string NivelEstudiosSIRHUConTitulo { get; set; }
        public string NivelEstudiosSIRHUSinTitulo { get; set; }
    }
    public class TiposPersonal
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string CodigoIOSFA { get; set; }
        public bool PCI { get; set; }
        public bool Militar { get; set; }
        public bool Docente { get; set; }
        public bool Civil { get; set; }
        public bool LiquidaHaberes { get; set; }

    }
    public class TiposPlantas
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string CodigoSIRHU { get; set; }
        public bool Elegible { get; set; }
    }
    public class FamiliaresDTO
    {
        public int Id { get; set; }
        public string Parentesco { get; set; }
        public int NumeroDocumento { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string FechaNacimiento { get; set; }
        public string Cuil { get; set; }
        public string FechaCasamiento { get; set; }
        public string Discapacidad { get; set; }
        public string Convive { get; set; }
        public string NivelEstudios { get; set; }
    }
    public class Parentescos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string NombreDGP { get; set; }
        public bool Hijo { get; set; }
        public bool Incapacitado { get; set; }
        public bool Esposa { get; set; }
        public bool Padre { get; set; }
    }

    public class NivelesEscolaridad
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string NombreDGP { get; set; }
    }
    public class Familiares
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public virtual Parentescos Parentesco { get; set; }
        public virtual NivelesEscolaridad NielEscolaridad { get; set; }
        public int NumeroDocumento { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public string Cuil { get; set; }
        public DateTime? FechaCasamiento { get; set; }
        public bool Discapacidad { get; set; }
        public bool Convive { get; set; }
        public virtual Personas UsuarioActualizador { get; set; }
        public DateTime FechaHoraActualizacion { get; set; }
        public DateTime? FechaBaja { get; set; }
        public string Ocupacion { get; set; }
        public decimal HaberBruto { get; set; }
        public byte[] Documentacion { get; set; }
        public virtual Personas UsuarioAutorizador { get; set; }
        public DateTime? Autorizado { get; set; }
        public DateTime? Rechazado { get; set; }
        public string ObservacionesRechazo { get; set; }
        public byte[] DocumentacionRespaldatoriaRechazo { get; set; }
        public bool ConEmbargo { get; set; }
    }

    public class TraePersona
    {
        public Int64 Id { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Grado { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Destino { get; set; }
        public byte[] Foto { get; set; }
        public string Celular { get; set; }
        public string Telefono { get; set; }
        public Int64 DNI { get; set; }
        public string Email { get; set; }
        public string Mensaje { get; set; }
        public int Estado { get; set; }
        public int Escalafon { get; set; }
        public string UAT { get; set; }
    }
    public class ConsultaRecibosHistoricosDTO
    {
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public int DNI { get; set; }
        public int CategoriaId { get; set; }
    }
    public class ULH
    {
        public int Id { get; set; }
        public string Abreviatura { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public string eMail { get; set; }
        public byte[] FirmaJefeULH { get; set; }
        public virtual Personas JefeSAF { get; set; }
        public virtual Personas EncULH { get; set; }
        public virtual Personas AuxULH { get; set; }
        public string Telefonos { get; set; }
        public bool eMailAprobaciones { get; set; }
        public bool Excluida { get; set; }
        public string Whatsapp1 {  get; set; }
        public string Whatsapp2 {  get; set; }

        public string ObtenerImageSrc()
        {
            return ImagesService.ObtenerImgSrc(FirmaJefeULH);
        }
        public void CambiarImagen(byte[] bytes)
        {
            FirmaJefeULH = bytes;
        }
    }

    public class Unidades
    {
        public int Id { get; set; }
        public string Abreviatura { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public virtual ULH ULH { get; set; }
        public virtual SAF SAF { get; set; }
        public virtual SucursalesBNA SucursalBNA { get; set; }
        public virtual ConceptosHaberes ComisionDescuento { get; set; }
        public string Calle { get; set; }
        public string Numero { get; set; }
        public string CodigoPostal { get; set; }
        public string Localidad { get; set; }
        public virtual Provincias Provincia { get; set; }
        public string Telefono { get; set; }
        public string FAX { get; set; }
        public string CUIT { get; set; }
        public virtual Localidades LocalidadCCD { get; set; }
        public virtual ZonasUnidades Zona { get; set; }
        public decimal PorcentajeZonaMilitar { get; set; }
        public decimal PorcentajeZonaCivil { get; set; }
        public decimal PorcentajeZonaDocente { get; set; }
        public decimal PorcentajeRegfrigerioEspecifico { get; set; }
        public int FuenteFinanciamiento { get; set; }
        public int Programa { get; set; }
        public int Actividad { get; set; }
        public virtual ZonasAFIP ZonaAFIP { get; set; }
        public DateTime? FechaBaja { get; set; }
        public bool ExcentoGanancias { get; set; }
        public bool PermiteZonaEspecifica { get; set; }
        public bool Liceo { get; set; }
        public bool RefrigerioProporcional { get; set; }

    }
    public class ZonasAFIP
    {
        public int Id { get; set; }
        public string Nomnre { get; set; }
        public string CodigoAFIP { get; set; }

    }
    public class Provincias
    {
        public int Id { get; set; }
        public string Nomnre { get; set; }
        public string CodigoBNA { get; set; }
        public string CodigoIAF { get; set; }
        public int UbicacionGeografica { get; set; }
    }

    public class OpcionesPrestamos
    {
        public int Id { get; set; }
        public virtual Prestamos Prestamo { get; set; }
        public decimal ImportePrestado { get; set; }
        public decimal ImporteCuota { get; set; }
        public int CantidadCuotas { get; set; }
        public decimal ImporteCuotaSocial { get; set; }
    }


    public class SucursalesBNA
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Domicilio { get; set; }
        public string Jurisdiccion { get; set; }
        public string Telefono { get; set; }
        public string CodigoPostal { get; set; }
        public string Latitud { get; set; }
        public string Longitud { get; set; }
        public string CodigoHtml { get; set; }
        public int CodigoBNA { get; set; }

    }
    public class BuscaPersonas
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public virtual Personas Persona { get; set; }
        public Int64 DNIBuscado { get; set; }
        public string ApellidoBuscado { get; set; }
        public string NombreBuscado { get; set; }
    }

    public class Tutoriales
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
        public byte[] Video { get; set; }
    }

    public class Avisos
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Texto { get; set; }
        public DateTime? Baja { get; set; }
        public DateTime Vencimiento { get; set; }
        public bool OmiteHeaderFooter { get; set; }
        public virtual Colores Fondo { get; set; }
        public virtual Perfiles Perfil { get; set; }
        public bool Todos { get; set; }
        public bool SoloMensaje { get; set; }
        public byte[] Archivo1 { get; set; }
        public string NombreArchivo1 { get; set; }
        public byte[] Archivo2 { get; set; }
        public string NombreArchivo2 { get; set; }
        public DateTime Fecha { get; set; }
        public bool Persiste { get; set; }
        public bool TodosConceptos { get; set; }
        public virtual LiquidacionesMensuales Liquidacion { get; set; }
        public virtual ConceptosHaberes Concepto { get; set; }
        public decimal ImporteDesde { get; set; }
        public decimal ImporteHasta { get; set; }
    }
    public class AvisosVisto
    {
        public int Id { get; set; }
        public virtual Avisos Aviso { get; set; }
        public virtual Personas Persona { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime? TomaConocimiento { get; set; }
    }
    public class AvisosRenglones
    {
        public int Id { get; set; }
        public virtual Avisos Aviso { get; set; }
        public virtual Personas Persona { get; set; }
        public DateTime? FechaEnviado { get; set; }
    }

    public class TotalesDTO
    {
        public decimal Bruto { get; set; }
        public decimal Descuentos { get; set; }
    }
    public class ReenviosBNADTO
    {
        public int Id { get; set; }
        public string Denominacion { get; set; }
        public DateTime FechaCompensacion { get; set; }
        public int LiquidacionId { get; set; }
        public virtual List<ReenviosPersonasDTO> ListaPersonas { get; set; }
    }
    public class ReenviosPersonasDTO
    {
        public Int64 Id { get; set; }
        public bool Reenvia { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public Int64 DNI { get; set; }
        public int NOU { get; set; }
    }
    public class AltasPersonas
    {
        public Int64 Id { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Grado { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Destino { get; set; }
        public byte[] Foto { get; set; }
        public string Celular { get; set; }
        public string Telefono { get; set; }
        public Int64 DNI { get; set; }
        public string Email { get; set; }
        public string LugarCobro { get; set; }
        public string LatitudCobro { get; set; }
        public string LongitudCobro { get; set; }
        public string DomicilioCobro { get; set; }
        public string Password { get; set; }
        public bool EnMicPersonas20 { get; set; }
        public virtual Categorias Categoria { get; set; }
        public virtual ULH ULH { get; set; }
        public virtual Unidades Unidad { get; set; }
        public string Cuil { get; set; }
        public virtual Personas UsuarioActualizador { get; set; }
        public DateTime FechaHoraActualizacion { get; set; }
        public DateTime FechaIngreso { get; set; }
        public int AnosExtras { get; set; }
        public int MesesExtras { get; set; }
        public DateTime? Baja { get; set; }
        public virtual TiposDocumento TipoDocumento { get; set; }
        public virtual TiposSexo Sexo { get; set; }
        public virtual TiposEstadosCiviles EstadoCivil { get; set; }
        public virtual ArmasEspecialidades ArmaEspecialidad { get; set; }
        public string Calle { get; set; }
        public string Numero { get; set; }
        public string CodigoPostal { get; set; }
        public string Localidad { get; set; }
        public virtual Provincias Provincia { get; set; }
        public string ObtenerImageSrc()
        {
            return ImagesService.ObtenerImgSrc(Foto);
        }
        public void CambiarImagen(byte[] bytes)
        {
            Foto = bytes;
        }
    }
    public class PersonasCuentasBancarias
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public virtual SucursalesBNA Sucursal { get; set; }
        public DateTime? Solicitada { get; set; }
        public string Observaciones { get; set; }
        public virtual Personas AutorizadaULH { get; set; }
        public virtual Personas RechazadaULH { get; set; }
        public string ObservacionesULH { get; set; }
        public DateTime? FechaULH { get; set; }
        public virtual Personas EjecutadaCGE { get; set; }
        public string ObservacionesCGE { get; set; }
        public DateTime? FechaCGE { get; set; }
        public virtual EnviosBNA EnvioBNA { get; set; }
        public DateTime? FechaBaja { get; set; }
    }
    public class PersonasCuentasBancariasDTO
    {
        public List<CuentasBancariasDTO> Lista { get; set; }
    }
        public class CuentasBancariasDTO
    {
        public int Id { get; set; }
        public string Sucursal { get; set; }
        public DateTime? Solicitada { get; set; }
        public string Estado { get; set; }
        public int EstadoId { get; set; }
        public string Grado { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string DNI { get; set; }
        public bool Seleccionada { get; set; }
        public string Unidad { get; set; }
    }
    public class PersonasCuentasDTO
    {
        public Int64 Id { get; set; }
        public string Sucursal { get; set; }
        public DateTime? Actualizada { get; set; }
        public string Grado { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string DNI { get; set; }
        public string CBU { get; set; }
        public string NumeroCuenta { get; set; }
        public string TarjetaDebito { get; set; }
    }
    public class PersonasCuentasHistorial
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public DateTime? FechaHora { get; set; }
        public string CBU { get; set; }
        public string NumeroCuenta { get; set; }
        public string TarjetaDebito { get; set; }
        public string Observaciones { get; set; }
        public virtual Personas Actualizador { get; set; }
        public virtual SucursalesBNA Sucursal { get; set; }
    }
    public class PersonasCuentasHistorialDTO
    {
        public int Id { get; set; }
        public string FechaHora { get; set; }
        public string CBU { get; set; }
        public string NumeroCuenta { get; set; }
        public string TarjetaDebito { get; set; }
        public string Observaciones { get; set; }
        public string Actualizador { get; set; }
    }
    public class ApruebaSegurosDTO
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public DateTime? Solicitada { get; set; }
        public DateTime? Baja { get; set; }
        public string Estado { get; set; }
        public int EstadoId { get; set; }
        public string Grado { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string DNI { get; set; }
        public string Usuario { get; set; }
    }
    public class ReenviosHaberes
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public virtual LiquidacionesPersonas Liquidacion { get; set; }
        public DateTime Fecha { get; set; }
        public string Observaciones { get; set; }
        public virtual Personas Responsable { get; set; }
        public virtual EnviosBNA Envio { get; set; }
    }
    public class CrearReenviosBNADTO
    {
        public int Id { get; set; }
        public DateTime? FechaCompensacionGT { get; set; }
        public DateTime? FechaInicioTR { get; set; }
        public DateTime? FechaFinalTR { get; set; }
        public DateTime? FechaPagoGT { get; set; }
        public string NumeroSIDIF { get; set; }
        public string Observaciones { get; set; }
        public string Denominacion { get; set; }
        public List<ReenviosRenglonesDTO> Renglones { get; set; }
        public virtual TiposEnvios Tipo { get; set; }
        public virtual Personas Persona { get; set; }
    }
    public class ReenviosRenglonesDTO
    {
        public int Id { get; set; }
        public Int64 RenglonId { get; set; }
        public string Grado { get; set; }
        public bool Selecciona { get; set; }
        public string Apellidos { get; set; }
        public string Nombres { get; set; }
        public decimal Importe { get; set; }
        public string Periodo { get; set; }
        public int Cuenta { get; set; }
        public int Subcuenta { get; set; }
        public string CBU { get; set; }
    }

    public class TiposSegurosCabecera
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public decimal AmparoFamiliar { get; set; }
    }
    public class TiposSegurosRenglones
    {
        public virtual TiposSegurosCabecera Cabecera { get; set; }
        public int Id { get; set; }
        public virtual Categorias Categoria { get; set; }
        public string Nombre { get; set; }
        public decimal Poliza { get; set; }
        public decimal Cuota { get; set; }
        public double Coeficiente { get; set; }
        public int CantidadMeses { get; set; }
        public decimal Cuota56 { get; set; }
        public decimal Cuota65 { get; set; }
        public decimal Cuota70 { get; set; }
        public decimal Cuota80 { get; set; }
        public decimal Porcentaje56 { get; set; }
        public decimal Porcentaje65 { get; set; }
        public decimal Porcentaje70 { get; set; }
        public decimal Porcentaje80 { get; set; }
    }

    public class PersonasSeguros
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public virtual TiposSegurosRenglones TipoSeguro { get; set; }
        public DateTime? Alta { get; set; }
        public DateTime? Baja { get; set; }
        public virtual Personas CargadoPersona { get; set; }
        public virtual Personas ConfirmadoPersona { get; set; }
        public DateTime? Confirmado { get; set; }
        public string Observaciones { get; set; }
        public string ObservacionesBaja { get; set; }
        public virtual Personas ProcesadaBajaPersona { get; set; }
        public DateTime? ProcesadaBaja { get; set; }
        public byte[] AltaBeneficiario { get; set; }
        public byte[] Adhesion { get; set; }
        public string Token { get; set; }
        public byte[] QR { get; set; }
        public byte[] BajaBeneficiario { get; set; }
        public string ObservacionesRechazoAlta { get; set; }
        public string ObservacionesRechazoModificacion { get; set; }
        public string ObservacionesRechazoBaja { get; set; }
        public DateTime? Rechazado { get; set; }
        public virtual Personas RechazadoPor { get; set; }
        public bool Conyuge { get; set; }
        public bool AmparoFamiliar { get; set; }
        public decimal CuotaInicial { get; set; }
        public decimal PrimaInicial { get; set; }
        public DateTime? Anulado { get; set; }
        public byte[] ModificaBeneficiario { get; set; }
        public string ObservacionesModifica { get; set; }
        public DateTime? Modifica { get; set; }
        public DateTime? ProcesadaModificada { get; set; }
        public virtual Personas ProcesadaModificaPersona { get; set; }
        public virtual TiposSegurosRenglones TipoSeguroModifica { get; set; }
        public bool ConyugeModifica { get; set; }
        public bool AmparoFamiliarModifica { get; set; }
        public decimal CuotaInicialModifica { get; set; }
        public decimal PrimaInicialModifica { get; set; }
        public DateTime? RechazadoBaja { get; set; }
        public virtual Personas RechazadoPorBaja { get; set; }
        public DateTime? RechazadoModifica { get; set; }
        public virtual Personas RechazadoPorModifica { get; set; }
    }
    public class PersonasSegurosDTO
    {
        public int Id { get; set; }
        public string TipoSeguro { get; set; }
        public DateTime? Alta { get; set; }
        public DateTime? Baja { get; set; }
        public string Observaciones { get; set; }
        public int EstadoId { get; set; }
        public string Estado { get; set; }
        public string Prima { get; set; }
        public string ValorCuota { get; set; }
    }
    public class PersonasConceptosDTO
    {
        public int Id { get; set; }
        public string DNI { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Unidad { get; set; }
        public string Categoria { get; set; }
        public string Desde { get; set; }
        public string Hasta { get; set; }
        public string Concepto { get; set; }
        public string Codigo { get; set; }
        public string SubCodigo { get; set; }
        public string Valor { get; set; }
        public int EstadoId { get; set; }
        public string Estado { get; set; }
        public bool Masiva { get; set; }
        public DateTime? FechaCarga { get; set; }
        public string UsuarioCarga { get; set; }
        public bool ConBinario { get; set; }
        public string NOU { get; set; }
        public string DesdeOrigen { get; set; }
        public string HastaOrigen { get; set; }
        public string SubTotal { get; set; }
    }
    public class PersonasDescuentosDTO
    {
        public Int64 Id { get; set; }
        public string Concepto { get; set; }
        public decimal Importe { get; set; }
        public int EstadoId { get; set; }
        public string Estado { get; set; }
        public string FechaCancelacion { get; set; }
        public bool Cancelable { get; set; }
        public int CanceladoId { get; set; }
        public string Observaciones { get; set; }
    }
    public class PersonasConceptosCancelados
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public virtual ConceptosHaberes Concepto { get; set; }
        public string Observaciones { get; set; }
        public DateTime? AnulaCancelacion { get; set; }
        public DateTime? FechaCancelacion { get; set; }
    }
}
