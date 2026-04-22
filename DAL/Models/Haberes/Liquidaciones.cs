using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Commons;
using System.Data;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Twilio.Rest.Video.V1.Room.Participant;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using System.Security.Policy;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Permissions;

namespace DAL.Models
{
    public class MiViewModel
    {
        public int IdSeleccionado { get; set; }
        public List<SelectListItem> Opciones { get; set; }
    }

    public class CertificadosLibreDeuda
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public DateTime Fecha { get; set; }
        public string Observaciones { get; set; }
        public virtual Personas Usuario { get; set; }
        public byte[] Binario { get; set; }
        public byte[] Firma { get; set; }
        public string Token { get; set; }
        public DateTime? FechaBaja { get; set; }
        public byte[] QR { get; set; }
    }

    public class CertificadosLibreDeudaRenglones
    {
        public int Id { get; set; }
        public virtual CertificadosLibreDeuda Cabecera { get; set; }
        public string Concepto { get; set; }
        public decimal Importe { get; set; }
        public string Observaciones { get; set; }
    }
    public class LiquidacionesMensuales
    {
        public int Id { get; set; }
        public int LiquidacionId { get; set; }
        public string Nombre { get; set; }
        public int Periodo { get; set; }
        public decimal MinimoGananciasSoltero { get; set; }
        public decimal CambioDolar { get; set; }
        public decimal MinimoGananciasCasado { get; set; }
        public DateTime FechaPeriodoInicio { get; set; }
        public DateTime FechaPeriodoFinal { get; set; }
        public DateTime? FechaVencimientoRendicionCET { get; set; }
        public DateTime? UltimaLiquidacion { get; set; }
        public DateTime FechaCierreSubida { get; set; }
        public DateTime? FechaCierreDocumentacionCasinos { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaCierreFondosTerceros { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaAperturaSubida { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? FechaAperturaBajada { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? FechaEmisionRecibo { get; set; }
        public DateTime? FechaCierreCargaNovedades { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? FechaPago { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? FechaPublicacionDGAF { get; set; }
        public DateTime? FechaGeneraPlanillas { get; set; }
        public DateTime? FechaPublicacionULH { get; set; }

        public virtual List<DescuentosMensuales> DescuentosMensuales { get; set; }
        public virtual EscalasCabecera Escala { get; set; }
        public string TextoRecibo { get; set; }
        public virtual TiposLiquidaciones Tipo { get; set; }
        public DateTime? FechaBaja { get; set; }
        public DateTime? FechaCierreBloqueos { get; set; }
        public DateTime? FechaCotizacionDolarBNA { get; set; }
        public int NumeroCCD { get; set; }
        public double UnidadRetributivaDocente { get; set; }
        public double UnidadRetributivaCivil { get; set; }
        public int NumeroLoteSIRHU { get; set; }
        public string TokenDGAF { get; set; }
        public string TokenDPTO { get; set; }
        public string TokenDGP { get; set; }
        public string TokenOrganismos { get; set; }
        public string TokenUnificados { get; set; }
        public string NumeroSidifAportesPersonalesIOSFA { get; set; }
        public string NumeroSidifContribucionesPatronalesIOSFA { get; set; }
        public string NumeroSidifCargosVariosIOSFA { get; set; }
        public string Observaciones { get; set; }
        public DateTime? VencimientoOPIOSFA { get; set; }
        public DateTime? LiquidandoGlobal { get; set; }
        public DateTime? EjecucionCambioDestinos { get; set; }
        public bool LiquidaMilitares { get; set; }
        public bool LiquidaCiviles { get; set; }
        public bool LiquidaDocentes { get; set; }
        public bool Liquidaganancias {  get; set; }
        public bool LiquidaDescuentos { get; set; }
        public bool LiquidaEmbargos { get; set; }
        public byte[] QRDGAF { get; set; }
        public byte[] QRDPTO { get; set; }
        public byte[] QRDGP { get; set; }
        public byte[] QRUnificados { get; set; }
        public byte[] QROrganismos { get; set; }
        public string EstadoPago()
        {
            if (FechaPago == null)
            {
                return "Pendiente de Pago";
            }
            else
            {
                return "Previsto BNA el: " + Convert.ToDateTime(FechaPago).ToString("dd/MM/yyyy");
            }
        }
        public int EstadoPagoId()
        {
            if (FechaPago == null)
            {
                return 1;
            }
            else
            {
                return 2;
            }
        }
    }
    public class LiquidacionJuicioDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Autos { get; set; }
        public string Juzgado { get; set; }
        public string Expediente { get; set; }
    }
    public class LiquidacionJuicioRenglonesDTO
    {
        public int Id { get; set; }
        public string Grado { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public decimal TotalLiquidado { get; set; }
    }
    public class LiquidacionJuicioPeriodosDTO
    {
        public int Id { get; set; }
        public int Periodo { get; set; }
        public string Liquidacion { get; set; }
        public decimal Original { get; set; }
        public decimal Diferencia { get; set; }
        public decimal Nuevo { get; set; }
        public decimal Interes { get; set; }
        public decimal Importe { get; set; }
    }
    public class LiquidacionesJuiciosCabecera
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Autos { get; set; }
        public string Juzgado { get; set; }
        public string Observaciones { get; set; }
        public string Expediente { get; set; }
        public DateTime? FechaBaja { get; set; }
        public virtual Personas UsuarioBaja { get; set; }
    }
    public class LiquidacionesJuiciosRenglones
    {
        public int Id { get; set; }
        public virtual LiquidacionesJuiciosCabecera Cabecera { get; set; }
        public virtual Personas Persona { get; set; }
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public decimal TasaActiva { get; set; }
        public decimal TasaPasiva { get; set; }
        public decimal Total { get; set; }
    }
    public class LiquidacionesJuiciosPeriodos
    {
        public int Id { get; set; }
        public virtual LiquidacionesJuiciosRenglones Renglon { get; set; }
        public virtual LiquidacionesJuiciosCabecera Cabecera { get; set; }
        public virtual LiquidacionesMensuales Periodo { get; set; }
        public decimal ValorOriginal { get; set; }
        public decimal ValorNuevo { get; set; }
        public decimal Diferencia { get; set; }
        public decimal Interes { get; set; }
        public decimal Importe { get; set; }
    }
    public class EmbajadoresCabecera
    {
        public int Id { get; set; }
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public string Descripcion { get; set; }
    }
    public class EmbajadoresRenglones
    {
        public int Id { get; set; }
        public virtual EmbajadoresCabecera Cabecera { get; set; }
        public virtual Paises Pais { get; set; }
        public decimal Importe { get; set; }
    }
    public class DestinosSalariosFamiliares
    {
        public int Id { get; set; }
        public int Codigo { get; set; }
        public string Nombre { get; set; }
    }
    public class DestinosSalariosFamiliaresCabecera
    {
        public int Id { get; set; }
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public string Descripcion { get; set; }
    }
    public class DestinosSalariosFamiliaresRenglones
    {
        public int Id { get; set; }
        public virtual DestinosSalariosFamiliaresCabecera Cabecera { get; set; }
        public virtual DestinosSalariosFamiliares Destino { get; set; }
        public decimal Conyuge { get; set; }
        public decimal Hijo { get; set; }
        public decimal HijoDiscapacitado { get; set; }
        public decimal FamiliaNumerosa { get; set; }
        public decimal EscolaridadPreliminar { get; set; }
        public decimal EscolaridadPrimaria { get; set; }
        public decimal EscolaridadMediaSuperior { get; set; }
        public decimal AyudaEscolar { get; set; }
        public decimal Matrimonio { get; set; }
        public decimal Prenatal { get; set; }
        public decimal Nacimiento { get; set; }
        public decimal Adopcion { get; set; }
    }
    public class AnexosDGAF
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Orden { get; set; }
        public bool DGAF { get; set; }
        public bool DPTO { get; set; }
        public bool ULH { get; set; }
        public bool DGP { get; set; }
        public bool Unificados { get; set; }
        public bool Organismos { get; set; }
        public bool Auditoria { get; set; }
        public bool VistaPrevia { get; set; }
        public bool PDF { get; set; }
        public bool Excel { get; set; }
        public bool Binario { get; set; }
        public bool IndependienteLiquidacion { get; set; }
    }

    public class IOSFAAportesDTO
    {
        public Int64 DNI { get; set; }
        public string Cuil { get; set; }
        public int NOU { get; set; }
        public string NumeroIOSFA { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public decimal HaberRemunerativo { get; set; }
        public decimal HaberBruto { get; set; }
        public decimal AporteDescontado { get; set; }
        public decimal ContribucionPatronal { get; set; }
        public DateTime FechaLiquidacion { get; set; }
    }
    public class IOSFAPadronDTO
    {
        public string Unidad { get; set; }
        public int NOU { get; set; }
        public int Grado { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string TipoDocumento { get; set; }
        public Int64 NumeroDocumento { get; set; }
        public int Concepto { get; set; }
        public decimal Valor { get; set; }
        public decimal Porcentaje { get; set; }
        public string NumeroAfiliado { get; set; }
        public string Estado { get; set; }
        public DateTime? FechaBaja { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string CodigoEscalafon { get; set; }
        public string MotivoDeBaja { get; set; }
    }
    public class LiquidacionesAnexosDGAF
    {
        public int Id { get; set; }
        public virtual LiquidacionesMensuales Liquidacion { get; set; }
        public virtual AnexosDGAF Anexo { get; set; }
        public bool DGAF { get; set; }
        public bool DPTO { get; set; }
        public bool Organismos { get; set; }
        public bool ULH { get; set; }
        public bool DGP { get; set; }
        public bool Unificados { get; set; }
        public byte[] Binario { get; set; }
        public byte[] Excel { get; set; }
        public DateTime FechaHoraGeneracion { get; set; }
        public virtual Personas UsuarioGenerador { get; set; }
        public string NombreArchivo { get; set; }
    }
    public class TiposLiquidaciones
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public bool Principal { get; set; }
        public bool GestionCCD { get; set; }
        public bool Gestion1305 { get; set; }
        public bool SAC { get; set; }
        public bool Adelanto { get; set; }
    }
    public class LiquidacionesMensualesDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Periodo { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaCierreSubida { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaAperturaSubida { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? FechaAperturaBajada { get; set; }
        public int? CantidadGT { get; set; }
        public int? CantidadGT2 { get; set; }
        public int? CantidadGT3 { get; set; }
        public int? CantidadGT4 { get; set; }
        public int? CantidadGT5 { get; set; }
        public int? CantidadGT6 { get; set; }
        public int? CantidadGT7 { get; set; }
        public int? CantidadTR { get; set; }
        public int? CantidadEM { get; set; }
        public string ImporteGT { get; set; }
        public string ImporteGT2 { get; set; }
        public string ImporteGT3 { get; set; }
        public string ImporteGT4 { get; set; }
        public string ImporteGT5 { get; set; }
        public string ImporteGT6 { get; set; }
        public string ImporteGT7 { get; set; }
        public string ImporteTR { get; set; }
        public string ImporteEM { get; set; }
        public DateTime Fecha { get; set; }
        public int EstadoId { get; set; }
        public string Estado {  get; set; }
    }

    public class LiquidacionesDTO
    {
        public int Id { get; set; }
        public int LiquidacionId { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaCierreSubida { get; set; }
        public DateTime FechaAperturaSubida { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaEmisionRecibo { get; set; }
        public DateTime? UltimaLiquidacion { get; set; }
        public int Tipo { get; set; }
        public bool Liquidable { get; set; }

    }
    public class EnviosBNARenglonesDTO
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public string Grado { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string DNI { get; set; }
        public decimal Importe { get; set; }
        public int EstadoId { get; set; }
        public string Estado { get; set; }
        public string CuentaBNA { get; set; }
        public string TipoRenglon { get; set; }
        public string Liquidacion { get; set; }
        public DateTime Fecha { get; set; }
        public bool NivelEjercito { get; set; }
    }
    public class CertificacionRenglonesDTO
    {
        public Int64 Id { get; set; }
        public string Unidad { get; set; }
        public string Grado { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string DNI { get; set; }
        public string Estado { get; set; }
    }
    public class AnexosDGAFDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Administrador { get; set; }
        public int Orden { get; set; }
        public string FechaHora { get; set; }
        public bool VistaPrevia { get; set; }
        public bool PDF { get; set; }
        public bool Excel { get; set; }
        public bool Binario { get; set; }
        public bool PermiteSubir { get; set; }
    }
    public class PanelPartes
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string NombreUnidad { get; set; }
        public string Fecha { get; set; }
        public string Estado { get; set; }
        public int EstadoId { get; set; }
        public int CantidadNovedadesAprobadas { get; set; }
        public int CantidadNovedadesRechazadas { get; set; }
        public string Usuario { get; set; }
        public string Aprobador { get; set; }
        public string FechaHoraEnviado { get; set; }
        public string FechaHoraAprobado { get; set; }
        public string FechaExtension { get; set; }
    }
    public class Colores

    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class NovedadesDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Titulo { get; set; }
    }
    public class TutorialesDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public int Administrador { get; set; }
    }

    public class Liquidaciones
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; }
        public int EstadoId { get; set; }
        public int Tipo { get; set; }
        public int PersonaId { get; set; }
    }

    public class Recibo
    {
        public string ReciboPDF { get; set; }
    }
    public class LiquidacionesULH
    {
        public int Id { get; set; }
        public virtual ULH ULH { get; set; }
        public virtual LiquidacionesMensuales Liquidacion { get; set; }
        public DateTime? Certificado { get; set; }
        public virtual DependenciasULH DependenciaULH { get; set; }
        public virtual Personas Certificante { get; set; }
        public byte[] Binario { get; set; }
        public byte[] QR { get; set; }
        public byte[] QROfPers { get; set; }
        public string Token { get; set; }
        public string TokenOfPers { get; set; }
        public byte[] BinarioOfPers { get; set; }
        public string Estado()
        {
            if (Certificado == null)
            {
                return "Sin Certificar";
            }
            else
            {
                return "Certificado " + Convert.ToDateTime(Certificado).ToString("dd/MM/yyy");
            }
        }
        public int EstadoId()
        {
            if (Certificado == null)
            {
                return 1;
            }
            else
            {
                return 2;
            }
        }
    }
    public class AntiguedadesDocentes
    {
        public int Id { get; set; }
        public int Desde { get; set; }
        public int Hasta { get; set; }
        public decimal Porcentaje { get; set; }
    }

    public class LiquidacionesErrores
    {
        public int Id { get; set; }
        public virtual LiquidacionesMensuales Liquidacion { get; set; }
        public virtual Personas Personas { get; set; }
        public string Error { get; set; }
        public DateTime FechaHora { get; set; }
    }

    public class liquidacionesPersonasSacDTO
    {
        public Int64 PersonaId { get; set; }
        public decimal BrutoSAC { get; set; }
        public decimal Bruto { get; set; }
    }
    public class LiquidacionesPersonas
    {
        public Int64 Id { get; set; }
        public virtual LiquidacionesMensuales Liquidacion { get; set; }
        public virtual Personas Persona { get; set; }
        public virtual Unidades Unidad { get; set; }
        public virtual Categorias Categoria { get; set; }
        public decimal ImporteTraslado { get; set; }
        public decimal RemunerativoGanancias { get; set; }
        public decimal Seguros { get; set; }
        public virtual Personas Usuario { get; set; }
        public int Antiguedad { get; set; }
        public DateTime? FechaHoraCargo { get; set; }
        public virtual TiposPlantas Planta { get; set; }
        public byte[] QR { get; set; }
        public DateTime? Certificado { get; set; }
        public string IpCertificado { get; set; }
        public DateTime? UltimaConsulta { get; set; }
        public int NumeroRecibo { get; set; }
        public string NumeroCuentaBNA { get; set; }
        public int CantidadPersonasCCD { get; set; }
        public int CantidadPersonasCCDExcepcion { get; set; }
        public string Token { get; set; }
        public string Observaciones { get; set; }
        public int CantidadHorasDocente { get; set; }
        public bool Bloqueado { get; set; }
        public virtual Unidades UnidadOrigen { get; set; }
        public virtual Unidades UnidadDestino { get; set; }
        public virtual LiquidacionesPersonas ModificaCCD { get; set; }
        public DateTime? ExpedienteFecha { get; set; }
        public string ExpedienteNro { get; set; }
        public string DocumentoNro { get; set; }
        public DateTime? DocumentoFecha { get; set; }
        public int DistanciaKm { get; set; }
        public int KilometrosExtras { get; set; }
        public int DiasDeViaje { get; set; }
        public int DiasExtra { get; set; }
        public bool CargoDocente { get; set; }
        public bool NoCorrespondeCCD { get; set; }
        public virtual DependenciasULH Dependencia { get; set; }
        public int NumeroOrden { get; set; }
        public decimal Bruto { get; set; }
        public decimal BrutoSAC { get; set; }
        public decimal Descuentos { get; set; }
        public decimal ContribucionOSocial { get; set; }
        public decimal Neto { get; set; }
        public decimal Disponible { get; set; }
        public decimal Remunerativo { get; set; }
        public decimal PagoACuentaArt8 { get; set; }
        public decimal RemunerativoCivil { get; set; }
        public decimal RemunerativoDocente { get; set; }
        public decimal RemunerativoClero { get; set; }
        public decimal RemunerativoMilitar { get; set; }
        public decimal NoRemunerativo { get; set; }
        public decimal NoRemunerativoCivil { get; set; }
        public decimal GananciasEjercicioAnterior { get; set; }
        public decimal NoRemunerativoDocente { get; set; }
        public decimal NoRemunerativoClero { get; set; }
        public decimal PorcentajeALiquidar { get; set; }
        public bool LiquidaDescuentosDeLey { get; set; }
        public bool LiquidaDescuentosEntidades { get; set; }
        public bool LiquidaEmbargos { get; set; }
        public bool LiquidacionContribucionesPatronales { get; set; }
        public int DiasProporcionales { get; set; }
        public decimal NoRemunerativoMilitar { get; set; }
        public decimal RemuneracionTotal { get; set; }
        public decimal ZonaDesfavorable { get; set; }
        public decimal SAC { get; set; }
        public decimal IncrementoSalarial { get; set; }
        public decimal HorasExtras { get; set; }
        public decimal DescuentosLey { get; set; }
        public decimal Transitorios { get; set; }
        public decimal Aportes { get; set; }
        public decimal OSocial { get; set; }
        public virtual EstadosCET EstadoCET { get; set; }
        public decimal Sindicatos { get; set; }
        public decimal DescontadoGanancias { get; set; }
        public decimal ReintegradoGanancias { get; set; }
        public decimal ConceptosJubilacion { get; set; }
        public decimal BrutoAntartico { get; set; }
        public bool PaseAntartico { get; set; }
        public DateTime FechaEscalaHaberes { get; set; }
        public DateTime? FechaEfectivizacionCCD { get; set; }
        public bool Casado { get; set; }
        public decimal Prorrateables { get; set; }
        public bool LiquidaHaberesComplementaria { get; set; }
        public bool Matrimonio { get; set; }
        public bool Retirado { get; set; }
        public bool Viuda { get; set; }
        public bool ExentoGananciasAntartico { get; set; }
        public virtual Unidades UnidadFinal { get; set; }
        public string MotivoCargo { get; set; }
        public decimal ImporteCargo { get; set; }
        public string Estado()
        {
            if (UltimaConsulta == null && Certificado==null)
            {
                return "Sin Consultar";
            }
            else if (UltimaConsulta != null && Certificado == null && Observaciones == null)
            {
                return "Sin Justificar";
            }
            else if (UltimaConsulta != null && Certificado == null)
            {
                return "Sin Certificar";
            }
            else if (Certificado != null)
            {
                return "Certificado " + Convert.ToDateTime(Certificado).ToString("dd/MM/yyy");
            }
            else
            {
                return "";
            }
        }
        public int EstadoId()
        {
            if (UltimaConsulta == null && Certificado == null)
            {
                return 1;
            }
            else if (UltimaConsulta != null && Certificado == null)
            {
                return 2;
            }
            else if (Certificado != null)
            {
                return 3;
            }
            else
            {
                return 0;
            }
        }
    }

    public class TiposTareas
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string CodigoSIRHU { get; set; }
    }
    public class LiquidacionesFamiliaresCCD
    {
        public int Id { get; set; }
        public virtual LiquidacionesPersonas Persona { get; set; }
        public virtual Familiares Familiar { get; set; }
        public virtual Parentescos TipoPariente { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string DNI { get; set; }
    }
    public class Pasajes
    {
        public int Id { get; set; }
        public int KmDesde { get; set; }
        public int KmHasta { get; set; }
        public decimal Porcentaje { get; set; }
    }
    public class Traslados
    {
        public int Id { get; set; }
        public virtual Categorias Categoria { get; set; }
        public int KmDesde { get; set; }
        public int KmHasta { get; set; }
        public decimal Porcentaje { get; set; }
    }
    public class Cargas
    {
        public int Id { get; set; }
        public virtual Categorias Categoria { get; set; }
        public decimal Porcentaje { get; set; }
        public decimal Familia { get; set; }
        public decimal Kilometros { get; set; }
    }
    public class ImporteViajes
    {
        public int Id { get; set; }
        public virtual Categorias Categoria { get; set; }
        public decimal Viaticos { get; set; }
        public decimal ViaticosFamilia { get; set; }
        public decimal TopeKilometros { get; set; }
        public int DiasAnteriores { get; set; }
        public int DiasPosteriores { get; set; }
    }
    public class Localidades
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }

    public class Distancias
    {
        public int Id { get; set; }
        public virtual Localidades LocalidadOrigen { get; set; }
        public virtual Localidades LocalidadDestino { get; set; }
        public decimal Dias { get; set; }
        public decimal DistanciaKm { get; set; }
    }
    public class TiempoMinimoGradoMaximo
    {
        public int Id { get; set; }
        public virtual Categorias Categoria { get; set; }
        public virtual ArmasEspecialidades Arma { get; set; }
        public int MesesTiempoMinimoCuerpoComando { get; set; }
        public int MesesTiempoMinimoCuerpoProfesional { get; set; }
        public bool GradoMaximoCuerpoComando { get; set; }
        public bool GradoMaximoCuerpoProfesional { get; set; }
    }
    public class SMVM
    {
        public int Id { get; set; }
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public decimal Importe { get; set; }
    }

    public class SeleccionaCCDDTO
    {
        public int Id { get; set; }
        public virtual List<SeleccionaCCDRenglonesDTO> Renglones { get; set; }
    }
    public class SeleccionaCCDRenglonesDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public bool Seleccionar { get; set; }
    }

    public class ConceptosDGP
    {
        public int Id { get; set; }
        public int Version { get; set; }
        public int Columna { get; set; }
        public int Codigo { get; set; }
        public string Subcodigo { get; set; }
    }
    public class PorcentajesCalde
    {
        public int Id { get; set; }
        public virtual Categorias Categoria { get; set; }
        public virtual TipoPais TipoPais { get; set; }
        public decimal Porcentaje { get; set; }
    }

    public class TipoPais
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class PersonasContratosAlquiler
    {
        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public DateTime? FechaBaja { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public virtual Personas Persona { get; set; }   
        public DateTime? Aprobado { get; set; }
        public DateTime? AprobadoDesde { get; set; }
        public DateTime? AprobadoHasta { get; set; }
        public DateTime? Rechazado { get; set; }
        public string MotivoRechazo { get; set; }
        public virtual Personas Aprobador { get; set; }
        public byte[] ContratoBinario { get; set; }
    }
    public class ConceptosGananciasDTO
    {
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public string Cuil { get; set; }
    }
    public class RecibosAlquilerLiquidaDTO
    {
        public int Id { get; set; }
        public int NivelId { get; set; }
        public int ZonaId { get; set; }
        public decimal ImporteComprobante { get; set; }
        public decimal Importe { get; set; }
        public decimal ImporteMaximo { get; set; }
        public string NumeroComprobante { get; set; }
        public DateTime FechaPeriodoInicio { get; set; }
    }
    public class PersonasRecibosAlquiler
    {
        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public DateTime Periodo { get; set; }
        public DateTime FechaRecibo { get; set; }
        public virtual PersonasContratosAlquiler Contrato { get; set; }
        public DateTime? Aprobado { get; set; }
        public DateTime? Rechazado { get; set; }
        public string MotivoRechazo { get; set; }
        public virtual Personas Aprobador { get; set; }
        public byte[] Recibo { get; set; }
        public virtual LiquidacionesRenglones Liquidado { get; set; }
    }
    public class 
        LiquidacionesRenglones
    {
        public Int64 Id { get; set; }
        public virtual LiquidacionesMensuales Liquidacion { get; set; }
        public virtual LiquidacionesPersonas Persona { get; set; }
        public virtual ConceptosHaberes Concepto { get; set; }
        public virtual PersonasEmbargos Embargo { get; set; }
        public decimal Importe { get; set; }
        public decimal ImporteBloqueado { get; set; }
        public string Observaciones { get; set; }
        public int Periodo { get; set; }
        public virtual DescuentosMensualesRenglones DescuentoRenglon { get; set; }
        public virtual ClasificadorGastos ClasificadorGastos { get; set; }
        public virtual PersonasConceptos PersonaConceto { get; set; }
        public int Moneda { get; set; }
        public bool NoPresupuestario { get; set; }
        public bool OcultaRecibo { get; set; }
        public bool DevolverEmbargo { get; set; }
        public int EnvioRenglonId { get; set; }
        public decimal ImporteMonedaExtranjera { get; set; }
        public virtual RecibosAlquiler ReciboAlquiler { get; set; }
    }
    public class ComparaRenglones
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public virtual ConceptosHaberes ConceptoOrigen { get; set; }
        public virtual ConceptosHaberes ConceptoDestino { get; set; }
        public decimal Importe { get; set; }
        public decimal Porcentaje { get; set; }
        public virtual Personas PersonaReemplaza { get; set; }
    }
    public class LiquidacionesRenglonesDTO
    {
        public Int64 Id { get; set; }
        public string Concepto { get; set; }
        public string SubConcepto { get; set; }
        public string Descripcion { get; set; }
        public decimal Ingresos { get; set; }
        public decimal Egresos { get; set; }
        public decimal Bloqueado { get; set; }
        public string Observaciones { get; set; }
        public int Orden { get; set; }
        public bool Administrador { get; set; }
    }
    public class Bloqueos
    {
        public int Id { get; set; }
        public virtual LiquidacionesMensuales Liquidacion { get; set; }
        public virtual Personas Persona { get; set; }
        public string Tipo { get; set; }
        public string Motivo { get; set; }
        public virtual ConceptosHaberes Concepto { get; set; }
        [DisplayFormat(DataFormatString = "{0:0.00}", ApplyFormatInEditMode = true)]
        public decimal Importe { get; set; }
        public DateTime? FechaBaja { get; set; }
        public bool NoPresupuestario { get; set; }
        public bool Haberes { get; set; }
        public bool Embargos { get; set; }
        public bool Tesoreria { get; set; }
        public byte[] DocumentacionRespaldatoria { get; set; }
        public virtual Personas Solicitante { get; set; }
        public virtual Personas Aprobador { get; set; }
        public virtual PersonasEmbargos Embargo { get; set; }
        public DateTime Solicitado { get; set; }
        public DateTime? Aprobado { get; set; }
        public DateTime? Rechazado { get; set; }
        public string MotivoRechazo { get; set; }
        public virtual LiquidacionesRenglones Renglon { get; set; }
        public DateTime? BajaPersona { get;set; }
        public DateTime? BajaPersonaReal { get; set; }
        public virtual TiposBajas TipoBaja { get; set; }
        public int EstadoId()
        {
            try
            {
                if (Aprobado == null && Rechazado == null)
                    return 1;
                else if (Aprobado != null)
                    return 2;
                else if (Rechazado != null)
                    return 3;
                else
                    return 0;
            }
            catch
            {
                return 0;
            }
        }
        public string Estado()
        {
            try
            {
                if (Aprobado == null && Rechazado == null)
                    return "Solicitado";
                else if (Aprobado != null)
                    return "Aprobado: " + Convert.ToDateTime(Aprobado).ToString("dd/MM/yyyy");
                else if (Rechazado != null)
                    return "Rechazado: " + Convert.ToDateTime(Rechazado).ToString("dd/MM/yyyy") + " - " + (MotivoRechazo == null ? "" : MotivoRechazo);
                else
                    return "";
            }
            catch
            {
                return "";
            }
        }
        public bool ConDocumentacion()
        {
            if (DocumentacionRespaldatoria == null)
                return false;
            else
                return true;
        }
    }
    public class NovedadesMasivas
    {
        public int Id { get; set; }
        public virtual LiquidacionesMensuales Liquidacion { get; set; }
        public string Observaciones { get; set; }
        public byte[] Binario { get; set; }
        public DateTime FechaHora { get; set; }
        public DateTime? Baja { get; set; }
        public decimal ImporteTotal { get; set; }
    }
    public class NovedadesParaULH
    {
        public int Id { get; set; }
        public string Observaciones { get; set; }
        public string FileName { get; set; }
        public byte[] Binario { get; set; }
        public DateTime FechaHora { get; set; }
        public DateTime? Baja { get; set; }
    }
    public class NovedadesMasivasDTO
    {
        public int Id { get; set; }
        public string Liquidacion { get; set; }
        public string Observaciones { get; set; }
        public DateTime FechaHora { get; set; }
        public decimal ImporteTotal { get; set; }
        public bool PermiteEditar { get; set; }
    }
    public class NovedadesParaULHDTO
    {
        public int Id { get; set; }
        public string Observaciones { get; set; }
        public DateTime FechaHora { get; set; }
    }

    public class TiposLiquidacionesVarias
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }

    public class EscalasIncapacidades
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Desde { get; set; }
        public decimal Hasta { get; set; }
        public decimal Porcentaje { get; set; }
        public virtual TiposLiquidacionesVarias Tipo { get; set; }
    }

    public class LiquidacionesVarias
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public virtual TiposLiquidacionesVarias Tipo { get; set; }
        public virtual Personas Persona { get; set; }
        public Int64 CausanteDNI { get; set; }
        public string CausanteApellido { get; set; }
        public string CausanteNombres { get; set; }
        public virtual Unidades Unidad { get; set; }
        public string Imputacion { get; set; }
        public string Expediente { get; set; }
        public string Antiguedad { get; set; }
        public string CodigoUnidadSLU { get; set; }
        public string BeneficiarioApellido { get; set; }
        public string BeneficiarioNombres { get; set; }
        public string BeneficiarioDNI { get; set; }
        public string TelefonoContacto { get; set; }
        public string Domicilio { get; set; }
        public string Localidad { get; set; }
        public virtual Provincias Provincia { get; set; }
        public virtual Categorias CausanteCategoria { get; set; }
        public string SituacionRevista { get; set; }
        public string Representado { get; set; }
        public string Observaciones { get; set; }
        public string LiquidacionReferencia { get; set; }
        public virtual EscalasIncapacidades EscalaIncapacidad { get; set; }
        public decimal ValorTenienteGeneral { get; set; }
        public decimal PorcentajeIncapacidad { get; set; }
        public decimal CoeficienteAplicado { get; set; }
        public decimal ImporteLiquidado { get; set; }
        public decimal LiquidacionAnterior { get; set; }
        public string ImporteLetras { get; set; }
        public string Token { get; set; }
        public virtual Personas UsuarioCarga { get; set; }
        public DateTime FechaCarga { get; set; }
        public DateTime? Baja { get; set; }
        public virtual Personas UsuarioBaja { get; set; }
        public byte[] Binario { get; set; }
        public DateTime? FechaLiquidacion { get; set; }
        public virtual LiquidacionesVarias Reliquida { get; set; }
        public int NumeroLiquidacionAnterior { get; set; }
        public int CantidadHaberes { get; set; }
        public int AnoLiquidacionAnterior { get; set; }
        public DateTime? FechaOP { get; set; }
        public int NumeroOP { get; set; }
        public int EjercicioOP { get; set; }
        public DateTime? FechaEnvioEquipoBanco { get; set; }
        public DateTime? FechaEnvioDivGastos { get; set; }
        public string ObservacionesDptoCont { get;set; }
    }
    public class LiquidacionesVariasDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string CausanteDNI { get; set; }
        public string CausanteApellido { get; set; }
        public string CausanteNombres { get; set; }
        public string Expediente { get; set; }
        public string BeneficiarioApellido { get; set; }
        public string BeneficiarioNombres { get; set; }
        public decimal ImporteLiquidado { get; set; }
        public int EstadoId { get; set; }
        public string Estado { get; set; }
        public DateTime? FechaLiquidacion { get; set; }
        public string TipoLiquidacion { get; set; }
        public string Numero { get; set; }
    }
    public class EstadosCET
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class CertificadoEfectivizacionTraslado
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public DateTime FechaHora { get; set; }
        public virtual LiquidacionesPersonas Liquidacion { get; set; }
        public string Token { get; set; }
        public byte[] QR { get; set; }
        public string VehiculoInscripto { get; set; }
        public DateTime? FechaBaja { get; set; }
        public virtual Personas UsuarioBaja {get;set;}
        public DateTime? EnviadoCGE { get; set; }
        public virtual EstadosCET EstadoCET { get; set; }
        public virtual Personas EnviadoCGEPor { get; set; }
        public byte[] DocumentacionRespaldatoria { get; set; }
        public string NombreArchivoDocumentacionRespaldatoria { get; set; }
        public DateTime? Rechazado { get; set; }
        public DateTime? Aprobado { get; set; }
        public DateTime? AprobadoCargp { get; set; }
        public string MotivoRechazo { get; set; }
        public virtual Personas UsuarioRechazaAprueba { get; set; }
        public virtual Personas UsuarioCarga { get; set; }
        public decimal ImporteCargo { get; set; }
        public decimal PorcentajeDescuento { get; set; }
        public decimal SaldoCargo { get; set; }
        public string MotivoCargo { get; set; }
        public string MotivoReversionCargo { get; set; }
    }
    public class CertificadoEfectivizacionTrasladoDTO
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public DateTime FechaHora { get; set; }
        public virtual LiquidacionesPersonas Liquidacion { get; set; }
        public string Token { get; set; }
        public byte[] QR { get; set; }
        public string VehiculoInscripto { get; set; }
        public DateTime? FechaBaja { get; set; }
        public virtual Personas UsuarioBaja { get; set; }
        public DateTime? EnviadoCGE { get; set; }
        public virtual Personas EnviadoCGEPor { get; set; }
        public byte[] DocumentacionRespaldatoria { get; set; }
        public string NombreArchivoDocumentacionRespaldatoria { get; set; }
        public List<CertificadoEfectivizacionTrasladoFamiliaresDTO> Familiares { get; set; }
    }
    public class CertificadEfectivizacionTrasladoPersonas
    {
        public int Id { get; set; }
        public virtual CertificadoEfectivizacionTraslado Cabecera { get; set; }
        public virtual Familiares Familiar { get; set; }
        public virtual Parentescos TipoPariente { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string DNI { get; set; }

    }

    public class DocumentosGlobales
    {
        public int Id { get; set; }
        public virtual LiquidacionesMensuales Liquidacion { get; set; }
        public virtual Personas UsuarioActualizador { get; set; }
        public virtual ULH ULH { get; set; }
        public string Observaciones { get; set; }
        public byte[] Binario { get; set; }
        public DateTime FechaHora { get; set; }
        public DateTime? Baja { get; set; }
        public DateTime? EnviadoCGE { get; set; }
        public virtual Personas UsuarioEnvioCGE {get;set;}
        public string Token { get; set; }
        public virtual Personas UsuarioAprobador { get; set; }
        public DateTime? Devuelto { get; set; }
        public DateTime? Aprobado { get; set; }
        public string MotivoDevolucion { get; set; }
        public DateTime? CierreExtendido { get; set; }
        public string MotivoExtendion { get; set; }
    }
    public class CertificadosLibreDeudaDTO
    {
        public int Id { get; set; }
        public string Apellido { get; set; }
        public string Nombres {  get; set; }
        public string Categoria { get; set; }
        public string Unidad { get; set; }
        public DateTime? Fecha { get; set; }
        public string Observaciones { get; set; }
    }
    public class DocumentosGlobalesDTO
    {
        public int Id { get; set; }
        public string Liquidacion { get; set; }
        public string Observaciones { get; set; }
        public DateTime FechaHora { get; set; }
        public bool PermiteEditar { get; set; }
        public string ULH { get; set; }
        public string Usuario { get; set; }
    }

    public class Coeficientes1305
    {
        public int Id { get; set; }
        public virtual LiquidacionesMensuales Liquidacion { get; set; }
        public decimal ValorEscala { get; set; }
        public decimal ValorRegularizado { get; set; }
        public double PorcentajeRegularizacion { get; set; }
        public double TasaPasiva { get; set; }
    }
    public class NivelesAlquileres
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class DocumentosValidacion
    {
        public int Id { get; set; }
        public virtual TiposDocumentosValidacion TipoDocumento { get; set; }
        public virtual EquiposValidacion Equipo { get; set; }
        public string Observaciones { get; set; }
        public DateTime? Fecha { get; set; }
        public DateTime? ValidadoIA { get; set; }
        public DateTime? ValidadoPersona { get; set; }
        public byte[] IFGFC { get; set; }
        public byte[] Archivo1 { get; set; }
        public byte[] Archivo2 { get; set; }
        public byte[] Archivo3 { get; set; }
        public byte[] Archivo4 { get; set; }
        public byte[] Archivo5 { get; set; }
        public virtual SAF SAF { get; set; }
        public virtual Personas Persona { get; set; }
        public DateTime? Baja { get; set; }
        public DateTime? Rechazado { get; set; }
        public string MotivoRechazo { get; set; }
        public string MotivoAprobacion { get; set; }
    }
    public class ContratosAlquiler
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public DateTime? Fecha { get; set; }
        public string Locatario { get; set; }
        public string CUIT { get; set; }
        public string Direccion { get; set; }
        public decimal ValorMensual { get; set; }
        public decimal NuevoValorMensual { get; set; }
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public DateTime? Enviado { get; set; }
        public DateTime? AutorizadoS1 { get; set; }
        public DateTime? Autorizado { get; set; }
        public DateTime? Cancelado { get; set; }
        public DateTime? FechaCarga { get; set; }
        public string MotivoCancelado { get; set; }
        public byte[] QRFirma { get; set; }
        public byte[] QRFirmaAutorizado { get; set; }
        public byte[] Contrato { get; set; }
        public byte[] Resolucion { get; set; }
        public byte[] MensajeMilitar { get; set; }
        public byte[] NegacionVivienda { get; set; }
        public byte[] DDJJ { get; set; }
        public byte[] ActaCareceVivienda { get; set; }
        public byte[] ComprobantePrimerPago { get; set; }
        public string NumeroMensajeMilitar { get; set; }
        public DateTime? MensajeMilitarDesde { get; set; }
        public DateTime? MensajeMilitarHasta { get; set; }
        public virtual NivelesAlquileres Nivel { get; set; }
        public virtual ZonasUnidades Zona { get; set; }
        public byte[] QR { get; set; }
        public byte[] QRAutorizador { get; set; }
        public DateTime? Baja { get; set; }
        public virtual Ejercicios Ejercicio { get; set; }
        public virtual Personas Autorizador { get; set; }
        public virtual Personas AutorizadorS1 { get; set; }
        public string MotivoRechazo { get; set; }
        public DateTime? Rechazado { get; set; }
        public string Token { get; set; }
        public string TokenAutorizador { get; set; }
        public string Locatario_2 { get; set; }
        public string Locatario_3 { get; set; }
        public string CUIT_2 { get; set; }
        public string CUIT_3 { get; set; }
        public string CUIT_Inmobiliaria { get; set; }
        public string Inmobiliaria { get; set; }

    }
    public class ContratosAlquilerDTO
    {
        public int Status { get;set; }
        public string Mensaje { get; set; }
        public int Id { get; set; }
        public string Token { get; set; }
        public string Locatario { get; set; }
        public string CUIT { get;set; }
        public DateTime? Fecha { get; set; }
        public string Direccion { get; set; }
        public decimal ValorMensual { get; set; }
        public decimal NuevoValorMensual { get; set; }
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public DateTime? FechaEnviado { get; set; }
        public DateTime? Rechazado { get; set; }
        public string MotivoRechazo { get; set; }
        public byte[] Contrato { get; set; }
        public byte[] NegacionVivienda { get; set; }
        public byte[] Resolucion { get; set; }
        public byte[] MensajeMilitar { get; set; }
        public byte[] ActaCareceVivienda { get; set; }
        public byte[] ComprobantePrimerPago { get; set; }
        public string NumeroMensajeMilitar { get; set; }
        public DateTime? MensajeMilitarDesde { get; set; }
        public DateTime? MensajeMilitarHasta { get; set; }
        public string Nivel { get; set; }
        public byte[] QR { get; set; }
        public string Locatario_2 { get; set; }
        public string Locatario_3 { get; set; }
        public string CUIT_2 { get; set; }
        public string CUIT_3 { get; set; }
        public string CUIT_Inmobiliaria { get; set; }
        public string Inmobiliaria { get; set; }
    }
    public class ListaRecibosAlquilerDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int Id { get; set; }
        public string Token { get; set; }
        public int ProximoPeriodoId { get; set; }
        public string ProximoPeriodoNombre { get; set; }
        public string PeriodosDesde { get; set; }
        public string PeriodosHasta { get; set; }
        public string CUITPersona { get; set; }
        public List<ReciboAlquilerDTO> Recibos { get; set; }
    }
    public class ReciboAlquilerDTO
    {
        public int Id { get; set; }
        public string Periodo { get; set; }
        public decimal ValorMensual { get; set; }
        public string Estado { get; set; }
        public bool Editable { get; set; }
        public byte[] Recibo { get; set; }
    }
    public class ListaDocumentosValidacionDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string UAT { get; set; }
        public int FiltroSAFId { get; set; }
        public int FiltroEquipoId { get; set; }
        public bool Administrador { get; set; }
        public List<DocumentoValidacionDTO> Documentos { get; set; }
    }
    public class ListaSAFDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string UAT { get; set; }
        public List<SAFDTO> Lista { get; set; }
    }
    public class SAFDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class GuardaDocumentoValidacionDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int Id { get; set; }
        public string UAT { get; set; }
        public string Observaciones { get; set; }
        public DateTime? Fecha { get; set; }
        public byte[] IFGFC { get; set; }
        public byte[] Archivo1 { get; set; }
        public byte[] Archivo2 { get; set; }
        public byte[] Archivo3 { get; set; }
        public byte[] Archivo4 { get; set; }
        public byte[] Archivo5 { get; set; }
        public bool ValidadoIA { get; set; }
        public bool RechazadoIA { get; set; }
        public string ObservacionesIA { get; set; }
        public bool ValidadoPersona { get; set; }
        public bool RechazadoPersona { get; set; }
        public string ObservacionesPersona { get; set; }
        public int TipoDocumentoId { get; set; }
    }
    public class GuardaEquipoValidacionDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int Id { get; set; }
        public string UAT { get; set; }
        public string Nombre { get; set; }
    }
    public class AsignaEquipoValidacionDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int EquipoId { get; set; }
        public string UAT { get; set; }
        public int DocumentoId { get; set; }
    }

    public class TiposDocumentosValidacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string ParametrosValidacion { get; set; }
    }
    public class EquiposValidacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public DateTime? Baja { get; set; }
    }
    public class ArchivosTiposDocumentosValidacion
    {
        public int Id { get; set; }
        public virtual TiposDocumentosValidacion Tipo { get; set; }
        public string NombreArchivo { get; set; }
    }
    public class DocumentoValidacionDTO
    {
        public int Id { get; set; }
        public DateTime? Fecha { get; set; }
        public DateTime? FechaValidadoIA { get; set; }
        public DateTime? FechaValidadoPersona { get; set; }
        public string Observaciones { get; set; }
        public string Estado { get; set; }
        public bool Editable { get; set; }
        public string Analsis { get; set; }
        public string SAF { get; set; }
        public string Tipo { get; set; }
        public string Archivo1 { get; set; }
        public string Archivo2 { get; set; }
        public string Archivo3 { get; set; }
        public string Archivo4 { get; set; }
        public string Archivo5 { get; set; }
        public string ParametrosValidacion { get; set; }
    }
    public class GrabaContratoDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string Token { get; set; }
        public int Id { get; set; }
        public string Locatario { get; set; }
        public string Locatario_2 { get; set; }
        public string Locatario_3 { get; set; }
        public string CUIT { get; set; }
        public string CUIT_2 { get; set; }
        public string CUIT_3 { get; set; }
        public string CUIT_Inmobiliaria { get; set; }
        public string Inmobiliaria { get; set; }
        public DateTime Fecha { get; set; }
        public string Direccion { get; set; }
        public decimal ValorMensual { get; set; }
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public DateTime FechaPrimerComprobante { get; set; }
        public DateTime MensajeMilitarHasta { get; set; }
        public byte[] Contrato { get; set; }
        public byte[] NegacionVivienda { get; set; }
        public byte[] ActaCareceVivienda { get; set; }
        public byte[] ComprobantePrimerPago { get; set; }
        public byte[] Resolucion { get; set; }
        public decimal NuevoValorMensual { get; set; }
    }
    public class GrabaReciboDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string Token { get; set; }
        public int Id { get; set; }
        public int ContratoId { get; set; }
        public int PeriodoId { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Importe { get; set; }
        public string Observaciones { get; set; }   
        public byte[] Recibo { get; set; }
        public byte[] FirmaOlografica { get; set; }
        public string NumeroComprobante { get; set; }
        public bool EliminaRecibo { get; set; }
    }
    public class TraeDatosAltasDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string Token { get; set; }
        public List<UnidadesDTO> Unidades { get; set; }
        public List<CategoriasDTO> Categorias { get; set; }
        public List<EstadosCivilesDTO> EstadosCiviles { get; set; }
    }
    public class GrabaAltasProvisoriasDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string Token { get; set; }
        public int UnidadId { get; set; }
        public int GradoId { get; set; }
        public int EstadoCivilId { get; set; }
        public DateTime? FechaIngreso { get; set; }
        public int DNI {  get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string CUIL { get; set; }
        public string eMail { get; set; }
        public string Whatsapp { get; set; }
        public string Sexo { get; set; }
        public string NumeroTramite { get; set; }
        public string EjemplarDNI { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public DateTime EmisionDNI { get; set; }
        public byte[] FotoDNI { get; set; }
        public byte[] Foto { get; set; }
    }

    public class UnidadesDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class CategoriasDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class EstadosCivilesDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }

    public class GeneraFichaSeguroDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string Token { get; set; }
        public string TokenFicha { get; set; }
    }
    public class EscalasAlquileres
    {
        public int Id { get; set; }
        public int Desde { get; set; }
        public int Hasta { get; set; }
        public virtual Categorias Grado { get; set; }
        public virtual NivelesAlquileres Nivel { get; set; }
        public decimal ImporteTope { get; set; }
        public virtual ZonasUnidades Zona { get; set; }

    }
    public class ZonasUnidades
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class RecibosAlquiler
    {
        public int Id { get; set; }
        public virtual ContratosAlquiler Contrato { get; set; }
        public virtual LiquidacionesMensuales Periodo { get; set; }
        public virtual LiquidacionesMensuales Pagado { get; set; }
        public string Observaciones { get; set; }
        public string NumeroComprobante { get; set; }
        public decimal ImporteComprobante { get; set; }
        public byte[] Recibo { get; set; }
        public byte[] FirmaOlografica { get; set; }
        public decimal Importe { get; set; }
        public decimal ImporteMaximo { get; set; }
        public virtual NivelesAlquileres Nivel { get; set; }
        public virtual Unidades Unidad { get; set; }
        public DateTime? Baja { get; set; }

    }
    public class ContratosDTO
    {
        public Int64 Id { get; set; }
        public string Categoria { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string DNI { get; set; }
        public string NOU { get; set; }
        public string Unidad { get; set; }
        public DateTime? Fecha { get; set; }
        public string Locador { get; set; }
        public string Direccion { get; set; }
        public string Estado { get; set; }
        public int EstadoId { get; set; }
    }
    public class RecibosAlquilerDTO
    {
        public Int64 Id { get; set; }
        public string Periodo { get; set; }
        public decimal Importe { get; set; }
        public decimal ImporteComprobante { get; set; }
        public decimal ImporteMaximo { get; set; }
        public string Estado { get; set; }
        public int EstadoId { get; set; }
    }
    public class BloqueosDTO
    {
        public int Id { get; set; }
        public string DNI { get; set; }
        public string NOU { get; set; }
        public string Grado { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Concepto { get; set; }
        public string Unidad { get; set; }
        public decimal Importe { get; set; }
        public int EstadoId { get; set; }
        public string Estado { get; set; }
        public bool ConDocumentacion { get; set; }
        public string Motivo { get; set; }
        public DateTime Solicitado { get; set; }
        public DateTime? BajaReal { get; set; }
        public string TipoBaja { get; set; }
        public bool Baja { get; set; }
    }
    public class ValoresLiquidacionDTO
    {
        public decimal Bruto { get; set; }
        public decimal Neto { get; set; }
        public decimal Haber { get; set; }
        public decimal RemunerativoOS { get; set; }
        public decimal Remunerativos { get; set; }
        public decimal NoRemunerativos { get; set; }
        public decimal Descuentos { get; set; }
        public decimal DescuentosLey { get; set; }
        public decimal AsignacionBasica { get; set; }
        public decimal BBMM { get; set; }
        public decimal BrutoSindicato { get; set; }
    }
    public class ReportesLiquidacionesDTO
    {
        public bool AltasDelPersonal { get; set; }
        public int LiquidacionId { get; set; }
        public bool EjecutaReporte { get; set; }
        public string Reporte { get; set; }
    }
    public class ExportaArchivoDTO
    {
        public int LiquidacionId { get; set; }
        public int TipoArchivoId { get; set; }
    }
}