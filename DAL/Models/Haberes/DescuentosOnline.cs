using DAL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Remotion.Linq.Parsing.ExpressionVisitors.MemberBindings;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Permissions;
using Twilio.Rest.Video.V1.Room.Participant;

namespace DAL.Models
{
        
    public class Entidades
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int CodigoCGE { get; set; }
        public string CodigoSLU { get; set; }
        public string Direccion { get; set; }
        public string Localizacion { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
        public bool Online { get; set; }
        public decimal PorcentajeDisponible { get; set; }
        public bool ActivaDisponible { get; set; }
        public bool Activa { get; set; }
        public bool IOSFA { get; set; }
        public bool ComisionDeArma { get; set; }
        public byte[] QR { get; set; }
        public bool ControlaConvenios { get; set; }
        public bool ConReportes { get; set; }
        public bool Sindicato { get; set; }
        public virtual Entidades DependeDe { get; set; }
        public bool GeneraToken { get; set; }
        public bool Retirados { get; set; }
        public bool Seguros { get; set; }
        public decimal PorcentajeComision { get; set; }
        public decimal ComisionMinima { get; set; }
        public decimal TopeCuotaSocial { get; set; }
        public bool Casino { get; set; }
        public bool BBMM { get; set; }
        public bool Dto1412 { get; set; }
        public bool OtrosDescuentos { get; set; }
        public bool CentrosRecreativos { get; set; }
        public bool Ley { get; set; }
        public string NombreGenerico { get; set; }
        public DateTime? FechaHoraModificacion { get; set; }
        public virtual ULH ULH { get; set; }
        public virtual SAF SAF { get; set; }
    }

    public class PanelEntidadesDTO
    {
        public int Id { get; set; }
        public int Codigo { get; set; }
        public string Nombre { get; set; }
        public string CodigoSLU { get; set; }
        public int EstadoId { get; set; }
        public string Estado { get; set; }
        public int EstadoConvenioId { get; set; }
        public string EstadoConvenio { get; set; }
    }

    public class EntidadesConcentradas
    {
        public int Id { get; set; }
        public virtual Entidades Concentradora { get; set; }
        public virtual Entidades Concentrada { get; set; }
    }
    public class TiposDescuentos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Letra { get; set; }
    }
    public class PrestamosCertificado
    {
        public int Id { get; set; }
        public virtual Prestamos Prestamo { get; set; }
        public virtual Prestamos Cabecera { get; set; }
        public string NumeroConvenio { get; set; }
        public decimal ValorCuota { get; set; }
        public string Observaciones { get; set; }
    }
    public class FichasSeguros
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public virtual Personas Persona { get; set; }
        public DateTime? FechaHora { get; set; }
        public DateTime? FechaRechazo { get; set; }
        public string MotivoRechazo { get; set; }
        public string FirmaOlografica { get; set; }
        public string FirmaOlograficaS1 { get; set; }
        public DateTime? FechaHoraFirmaS1 { get; set; }
        public virtual Personas FirmanteS1 { get; set; }
        public byte[] PDF { get; set; }
        public string Calle { get; set; }
        public string Numero { get; set; }
        public string Piso { get; set; }
        public string Departamento { get; set; }
        public string CodigoPostal { get; set; }
        public string Localidad { get; set; }
        public string Provincia { get; set; }
        public bool EsZurdo { get; set; }
        public decimal CapitalAsegurado { get; set; }
        public virtual List<FichaBeneficiarios> Beneficiarios { get; set; }
    }

    public class GestionAlquileresDTO
    {
        public int Id { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Locatario { get; set; }
        public string DNI { get; set; }
        public string Categoria { get; set; }
        public string Unidad { get; set; }
        public string Direccion { get; set; }
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public int EstadoId { get; set; }
        public string Estado { get; set; }
        public bool ConDDJJ { get; set; }
        public string FechaContrato { get; set; }
        public DateTime? FechaCarga { get; set; }
    }
    public class FichasSegurosListaDTO
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public DateTime FechaHora { get; set; }
        public string Calle { get; set; }
        public string Numero { get; set; }
        public string Piso { get; set; }
        public string Departamento { get; set; }
        public string CodigoPostal { get; set; }
        public string Localidad { get; set; }
        public string Provincia { get; set; }
        public string DNI { get; set; }    
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Categoria { get; set; }
        public string Unidad { get; set; }
        public bool Firmado { get; set; }
        public string Rechazado { get; set; }
    }
    public class MateoReciboDTO
    {
        public string Token { get; set; }
        public int TipoRecibo { get; set; }
        public int CantidadRecibos { get; set; }
        public string NombreArchivo { get; set; }
        public byte[] Recibo { get; set; }
        public int Status { get; set; }
        public string Mensaje { get;set; }
    }
    public class IniciaFichaSeguroDTO
    {
        public string Token { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string TokenFicha {  get; set; }
    }
    public class FichasSegurosDTO
    {
        public string Token { get; set; }
        public string FirmaOlografica { get; set; }
        public string FirmaOlograficaS1 { get; set; }
        public string Calle { get; set; }
        public string Numero { get; set; } 
        public string Piso { get; set; }   
        public string Departamento { get; set; }    
        public string CodigoPostal { get; set; }
        public string Localidad { get; set; }
        public bool EsZurdo { get; set; }
        public string Provincia { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public byte[] PDF { get; set; }
        public List<BeneficiariosDTO> Beneficiarios { get; set; }

    }
    public class TraeDatosPrestamoDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string Token { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public decimal DisponibleEntidades { get; set; }
        public decimal DisponibleIAF { get; set; }
        public string Grado { get; set; }
        public string Unidad { get; set; }
        public string Celular { get; set; }
        public string eMail { get; set; }
        public int DNI { get; set; }
        public bool SinNegativaAlquiler { get; set; }
        public List<TraeDatosPrestamoEntidadesDTO> Entidades { get; set; }
    }
    public class MateoIniciaDescuentoDTO
    {
        public string Whatsapp { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string Token { get; set; }
        public string TokenDescuento { get; set; }
    }
    public class MateoConfirmaPrestamoDTO
    {
        public string Token { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int EntidadId { get; set; }
        public decimal MontoSolicitado { get; set; }
        public byte[] DNIFrente { get;set; }
        public byte[] DNIReverso { get; set; }
        public byte[] Selfie { get; set; }
        public byte[] Firma { get; set; }
    }
    public class TraeDatosPrestamoEntidadesDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class TraeDatosFichaDTO
    {
        public string Token { get; set; }
        public string CUIL { get; set; }
        public string ApellidoYNombres { get; set; }
        public int DiaNacimiento { get; set; }
        public int MesNacimiento { get; set; }
        public int AnoNacimiento { get; set; }
        public decimal CapitalAsegurado { get; set; }
        public int DiaIngreso { get; set; }
        public int MesIngreso { get; set; }
        public int AnoIngreso { get; set; }
        public bool SoloFirmaS1 { get; set; }
        public string PDF { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string NombreFirmante { get; set; }
        public string CargoFirmante { get;set; }

    }
    public class TraeDatosSocioDTO
    {
        public string Token { get; set; }
        public Int64 DNI { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string eMail { get; set; }
        public string Grado { get; set; }
        public int CodigoGrado { get; set; }
        public string AbreviaturaGrado { get; set; }
        public string Unidad { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
    }
    public class TraeIngresosDTO
    {
        public string Token { get; set; }
        public int Codigo { get; set; }
        public List<PeriodosIngressoDTO> Periodos { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
    }
    public class PeriodosIngressoDTO
    {
        public int Periodo { get; set; }
        public decimal Importe { get; set; }
    }
    public class BeneficiariosDTO
    {
        public int Id { get; set; }
        public string ApellidoyNombres { get; set; }
        public string TipoyNumeroDocumento { get; set; }
        public string Parentesco { get; set; }
        public string Domicilio { get; set; }
        public decimal Porcentaje { get; set; }
    }
    public class FichaBeneficiarios
    {
        public int Id { get; set; }
        public virtual FichasSeguros Cabecera { get; set; }
        public string ApellidoyNombres { get; set; }
        public string TipoyNumeroDocumento { get; set; }
        public string Parentesco { get; set; }
        public string Domicilio { get; set; }
        public decimal Porcentaje { get; set; }
    }
    public class Prestamos
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public long LegajoId { get; set; }
        public DateTime FechaHora { get; set; }
        public virtual Entidades Entidad { get; set; }
        public virtual TiposDescuentos Tipo { get; set; }
        public decimal Disponible { get; set; }
        [Required(ErrorMessage = "Debe Ingresar un Monto Valido Inferior al Autorizado por Su ULH")]
        public decimal MontoDeseado { get; set; }
        public int CuotasDeseadas { get; set; }
        public DateTime? FechaAprobado { get; set; }
        public bool ValidadoIA { get; set; }
        public DateTime? FechaAprobadoEntidad { get; set; }
        public DateTime? Anulado { get; set; }
        public DateTime? FechaBajaEstimada { get; set; }
        public DateTime? FechaTransferido { get; set; }
        public DateTime? FechaHoraSolicitaAutorizacionULH { get; set; }
        public decimal MontoAprobado { get; set; }
        public int CuotasAprobadas { get; set; }
        public decimal MontoCuota { get; set; }
        public virtual Personas AprobadorULH { get; set; }
        public virtual Personas AprobadorEntidad { get; set; }
        public virtual Personas AprobadorUnidad { get; set; }
        public virtual EstadosPrestamos EstadoActual { get; set; }
        public int cuotasDescontadas { get; set; }
        public decimal Saldo { get; set; }
        public virtual ULH ULH { get; set; }
        public byte[] DNIFrente { get; set; }
        public byte[] DNIReverso { get; set; }
        public byte[] DNIConFoto { get; set; }
        public byte[] QR { get; set; }
        public byte[] ComprobanteTransferencia { get; set; }
        public byte[] ReciboHaberes { get; set; }
        public byte[] FirmaJefeSAF { get; set; }
        public string Token { get; set; }
        public string CBU { get; set; }
        public int Opcion { get; set; }
        public decimal RetribucionBrutaMensual { get; set; }
        public decimal DescuentosdeLey { get; set; }
        public decimal RetribucionMensual { get; set; }
        public decimal MontoDisponible30 { get; set; }
        public decimal MontoDisponible40 { get; set; }
        public decimal MontoDisponible { get; set; }
        public string ObservacionesTransferencia { get; set; }
        public string NumeroConvenioEntidad { get; set; }
        public string NumeroConvenioEntidadCuotaSocial { get; set; }
        public string MotivoRechazo { get; set; }
        public byte[] LegajoElectronico { get; set; }
        public virtual Prestamos ConvenioOriginal { get; set; }
        public int TokenPersona { get; set; }
        public byte[] FirmaOlografica { get; set; }
        public byte[] FirmaOlograficaConfirmacion { get; set; }
        public byte[] LegajoEntidad { get; set; }
        public bool LegajoIntegrado { get; set; }
        public DateTime? FechaReserva { get; set; }
        public DateTime? VencimientoToken { get; set; }
        public string TokenAutorizacionULH { get; set; }
        public string TokenAutorizacionJSAF { get; set; }
        public DateTime FechaExpiraTokenAutorizacion {  get; set; }
        public string SolicitudCorreccion { get; set; }
    }
    public class PrestamosCargaDTO
    {
        public virtual Entidades Entidad { get; set; }
        public virtual TiposDescuentos Tipo { get; set; }
        [Required(ErrorMessage = "Debe Ingresar un Monto Valido Inferior al Autorizado por Su ULH")]
        public decimal MontoDeseado { get; set; }
        public Int64 PersonaId { get; set; }
        public virtual List<PrestamosPrecanceladosDTO> Precancelaciones { get; set; }
    }
    public class EnviaPrestamoDTO
    {
        public string UAT { get; set; }
        public int Id { get; set; }
        public byte[] Foto { get; set; }
        public byte[] FotoDNIAnverso { get; set; }
        public byte[] FotoDNIReverso { get; set; }
        public byte[] FotoSosteniendoDNI { get; set; }
        public int NOU { get; set; }
        public int TipoPersonaId { get; set; }
        public decimal CFT { get; set; }
        public int EstadoId { get; set; }
        public string CBU { get; set; }
        public Int64 DNI { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Telefono { get; set; }
        public string Celular { get; set; }
        public string eMail { get; set; }
        public decimal Capital { get; set; }
        public int Cantidadcuotas { get; set; }
        public decimal ValorCuota { get; set; }
        public string Password { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public DateTime FechaSolicitado { get; set; }
        public string Mensaje { get; set; }
        public int Status { get; set; }
    }
    public class PrestamosPrecanceladosDTO
    {
        public int Id { get; set; }
        public string Entidad { get; set; }
        public int PrestamoId { get; set; }
        public string NumeroConvenio { get; set; }
        public decimal ValorCuota { get; set; }
        public bool Precancelar { get; set; }
    }
    public class PrestamosPrecancelados
    {
        public int Id { get; set; }
        public virtual Prestamos Prestamo { get; set; }
        public virtual Prestamos PrestamoCancela { get; set; }
        public string NumeroConvenio { get; set; }
        public decimal ValorCuota { get; set; }
        public bool Precancelar { get; set; }
    }
    public class EstadosPrestamos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public bool Completado { get; set; }
    }

    public class PrestamosEstados
    {
        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public virtual Prestamos Prestamo { get; set; }
        public virtual EstadosPrestamos Estado { get; set; }
        public string Observaciones { get; set; }
    }
    public class PrestamosDTO
    {
        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public int CodigoEntidad { get; set; }
        public string NombreEntidad { get; set; }
        public string TipoPrestamo { get; set; }
        public decimal MontoTotal { get; set; }
        public int CuotasTotales { get; set; }
        public int CuotasDescontadas { get; set; }
        public int CuotasRestantes { get; set; }
        public decimal MontoCuota { get; set; }
        public decimal Saldo { get; set; }
        public string Estado { get; set; }
        public int EstadoId { get; set; }
        public bool App { get; set; }
    }
    public class PrestamosULHDTO
    {
        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public int CodigoEntidad { get; set; }
        public string NombreEntidad { get; set; }
        public string TipoPrestamo { get; set; }
        public decimal MontoSolicitado { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal MontoCuota { get; set; }
        public decimal Saldo { get; set; }
        public string Estado { get; set; }
        public int EstadoId { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public long DNI { get; set; }
        public string Grado { get; set; }
        public string Entidad { get; set; }
        public string Token { get; set; }
    }
    public class PrestamosCGEDTO
    {
        public int Id { get; set; }
        public int LiquidacionId { get; set; }
        public int EntidadId { get; set; }
        public string Entidad { get; set; }
        public int Registros { get; set; }
        public decimal Solicitado { get; set; }
        public string Estado { get; set; }
        public int EstadoId { get; set; }
        public string FechaHoraSubida { get; set; }
        public string FechaAprobacion { get; set; }
        public string UsuarioSubida { get; set; }
        public string UsuarioAprobacion { get; set; }
        public int CodigoEntidad { get; set; }
        public bool Admin { get; set; }
    }

    public class PrestamosEntidadDTO
    {
        public int Id { get; set; }
        public bool LegajoIntegrado { get; set; }
        public DateTime FechaHora { get; set; }
        public int CodigoEntidad { get; set; }
        public string NombreEntidad { get; set; }
        public string TipoPrestamo { get; set; }
        public decimal MontoSolicitado { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal MontoCuota { get; set; }
        public decimal Saldo { get; set; }
        public string Estado { get; set; }
        public int EstadoId { get; set; }
        public int EntidadId { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string DNI { get; set; }
        public string Grado { get; set; }
        public string NumeroConvenioEntidad { get; set; }
        public bool SoloConsulta { get; set; }
        public bool LegajoEntidad { get; set; }
    }

    public class DocumentacionMensualCasinos
    {
       public int Id { get; set; }
        public virtual LiquidacionesMensuales Liquidaciones { get; set; }
        public virtual Entidades Entidad { get; set; }
        public string Token { get; set; }
        public DateTime? FechaSubida { get; set; }
        public DateTime? Enviado { get; set; }
        public DateTime? Aprobado { get; set; }
        public DateTime? Rechazado { get; set; }
        public string MotivoRechazo { get; set; }
        public byte[] Balance { get; set; }
        public byte[] RelacionComprobantes { get; set; }
        public byte[] ConciliacionBancaria { get; set; }
        public byte[] EstadoEjecucion { get; set; }
        public byte[] EstadoEconomicoFinanciero { get; set; }
        public byte[] LibroBanco { get; set; }
        public byte[] Tabulado { get; set; }
        public byte[] IngresosProporcionales { get; set; }
        public byte[] DepositosNoContabilizados { get; set; }
        public byte[] CuentasAPagar { get; set; }
        public byte[] ChequesLibradosyNoCobrados { get; set; }
        public byte[] Acta { get; set; }
        public virtual Personas UsuarioEnvia { get; set; }
        public virtual Personas UsuarioCarga { get; set; }
        public virtual Personas UsuarioAprobacion { get; set; }
    }
    public class DescuentosMensuales
    {
        public int Id { get; set; }
        public virtual LiquidacionesMensuales Liquidacion { get; set; }
        public virtual Entidades Entidad { get; set; }
        public int CantidadRegistros { get; set; }
        public decimal MontoSubido { get; set; }
        public decimal MontoDescontado { get; set; }
        public decimal MontoRechazado { get; set; }
        public int CantidadDescontado { get; set; }
        public int CantidadRechazado { get; set; }
        public byte[] BinarioSubida { get; set; }
        public byte[] SubidaFirmada { get; set; }
        public virtual Personas UsuarioSubida { get; set; }
        public DateTime? FechaHoraSubida { get; set; }
        public virtual List<DescuentosMensualesRenglones> Renglones { get; set; }
        public virtual Personas UsuarioAprobacion { get; set; }
        public DateTime? FechaHoraAprobacion { get; set; }
        public virtual Personas UsuarioDesaprobacion { get; set; }
        public DateTime? FechaHoraDesaprobacion { get; set; }
        public DateTime? FechaHoraLiquidacion { get; set; }
        public DateTime? FechaHoraBajada { get; set; }
        public string Token { get; set; }
        public virtual Personas EnviadoPor { get; set; }
        public DateTime? FechaHoraEnviadoCGE { get; set; }
        public byte[] QRFirma { get; set; }
        public DateTime? AnulaFirma { get; set; }
        public virtual Personas UsuarioAnulaFirma { get; set; }
        public string Estado()
        {
            if (FechaHoraSubida == null)
                return "Esperando Subida";
            if (FechaHoraSubida != null && FechaHoraEnviadoCGE==null && FechaHoraAprobacion==null)
                return "Esperando Firma";
            if (FechaHoraEnviadoCGE != null && FechaHoraAprobacion==null)
                return "Esperando Aprobacion";
            if (FechaHoraAprobacion != null && FechaHoraLiquidacion == null && MontoDescontado==0)
                return "Aprobado CGE";
            if (FechaHoraLiquidacion != null || MontoDescontado>0)
                return "Liquidado CGE";
            return "Sin Estado";
        }
        public int EstadoId()
        {
            if (FechaHoraSubida == null)
                return 1;
            if (FechaHoraSubida != null && FechaHoraEnviadoCGE == null && FechaHoraAprobacion == null && FechaHoraLiquidacion==null)
                return 2;
            if (FechaHoraEnviadoCGE != null && FechaHoraAprobacion == null)
                return 5;
            if (FechaHoraAprobacion != null && FechaHoraLiquidacion == null && MontoDescontado==0)
                return 3;
            if (FechaHoraLiquidacion != null || MontoDescontado > 0)
                return 4;
            return 0;
        }
    }

    public class PersonaDTO
    {
        public long Id { get; set; }
    }
    public class DescuentosMensualesDTO
    {
        public int Id { get; set; }
        public int Codigo { get; set; }
        public string LiquidacionNombre { get; set; }
        public string UsuarioSubida { get; set; }
        public DateTime? FechaHabilitacion { get; set; }
        public string FechaHoraSubida { get; set; }
        public string FechaAprobacion { get; set; }
        public DateTime? FechaCierre { get; set; }
        public int EstadoId { get; set; }
        public string Estado { get; set; }
        public string UsuarioAprobacion { get; set; }
        public int CantidadRegistros { get; set; }
        public decimal ImporteSubida { get; set; }
        public int CantidadLiquidado { get; set; }
        public decimal ImporteLiquidado { get; set; }
        public int CantidadRechazado { get; set; }
        public decimal ImporteRechazado { get; set; }
        public bool Concentradora { get;set; }
        public bool IOSFA { get; set; }
        public bool ConReportes { get; set; }
        public bool Retirados { get; set; }
        public bool Seguros { get; set; }
        public bool DescuentoIAF { get; set; }
        public string Token { get; set; }
        public bool BBMM { get; set; }
        public bool PermiteSubir { get; set; }
    }
    public class DocumentacionMensualesDTO
    {
        public int Id { get; set; }
        public string LiquidacionNombre { get; set; }
        public string UsuarioSubida { get; set; }
        public DateTime? FechaHabilitacion { get; set; }
        public string FechaHoraSubida { get; set; }
        public string FechaAprobacion { get; set; }
        public string FechaEnvio { get; set; }
        public string Entidad { get; set; }
        public string FechaRechazo { get; set; }
        public string MotivoRechazo { get; set; }
        public DateTime? FechaCierre { get; set; }
        public int EstadoId { get; set; }
        public string Estado { get; set; }
        public string UsuarioAprobacion { get; set; }
        public string UsuarioEnvio { get; set; }
        public string Token { get; set; }
        public bool PermiteSubir { get; set; }
    }

    public class SubCuentasCasinos
    {
        public int Id { get; set; }
        public int Codigo { get; set; }
        public string Nombre { get; set; }
        public bool Casino { get; set; }
        public bool BBMM { get; set; }
    }
    public class DescuentosMensualesRenglonesSubcuentas
    {
        public int Id { get; set; }
        public virtual DescuentosMensualesRenglones Renglon { get; set; }
        public virtual SubCuentasCasinos SubcuentaCasino { get; set; }
        public decimal Importe { get; set; }
    }
    public class DescuentosMensualesRenglones
    {
        public int Id { get; set; }
        public virtual DescuentosMensuales Cabecera { get; set; }
        public virtual Prestamos Prestamo { get; set; }
        public int NumeroCuota { get; set; }
        public decimal ImporteCuota { get; set; }
        public int CuotasRestantes { get; set; }
        public decimal SaldoRestante { get; set; }
        public decimal ImporteDescontado { get; set; }
        public decimal ImporteRechazado { get; set; }
        public string DNIError { get; set; }
        public int LineaError { get; set; }
        public string Error { get; set; }
        public int LiquidacionRenglonId { get; set; }
        public int LiquidacionRenglonCivilId { get; set; }
        public string ObservacionesDescuento { get; set; }
        public string ObservacionesSubida { get; set; }
        public virtual ConceptosDescuentos ConceptoDescuento { get; set; }
        public virtual Personas Persona { get; set; }
    }
    public class ConceptosDescuentos
    {
        public int Id { get; set; }
        public int Codigo { get; set; }
        public string SubCodigo { get; set; }
        public string Nombre { get; set; }
        public virtual Entidades Entidad { get; set; }
        public virtual ConceptosHaberes ConceptoHaber { get; set; }
        public virtual ConceptosHaberes ConceptoHaberCarga { get; set; }
    }

    public class CompruebaLegajosDTO
    {
        public Int64 Id { get; set; }
        public string DNI { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public decimal Disponible { get; set; }
    }
    public class EntidadesTiposDescuentos
    {
        public int Id { get; set; }
        public virtual Entidades Entidad { get; set; }
        public virtual TiposDescuentos Tipo { get; set; }
    }
}