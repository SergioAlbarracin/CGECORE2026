using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class MLiquidacionesDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<MLiquidaciones> Liquidaciones { get; set; }
    }
    public class MActualizaDatosPersonaDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string Mail { get; set; }
        public string Celular { get; set; }
        public string Password1 { get; set; }
        public string Password2 { get; set; }

    }
    public class MActualizaFotoDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public byte[] Foto { get; set; }
    }
    public class MLiquidaciones
    {
        public Int64 Id { get; set; }
        public DateTime? FechaEmisionRecibo { get; set; }
        public bool TomoConocimiento { get; set; }
        public string Nombre { get; set; }
        public string Token { get; set; }
    }
    public class MLiquidacionesRenglonesDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int LiquidacionId { get; set; }
        public List<MLiquidacionesRenglones> Renglones { get; set; }
    }
    public class MLiquidacionesRenglones
    {
        public Int64 Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public decimal Haberes { get; set; }
        public decimal Descuentos { get; set; }
    }
    public class MReciboDTO
    {
        public string UAT { get; set; }
        public int DNI { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public Int64 LiquidacionId { get; set; }
        public string Token { get; set; }
        public string ReciboBase64 {  get; set; }
        public byte[] Recibo { get; set; }
    }
    public class MTomaConocimientoDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string Token { get; set; }
        public Int64 Id { get; set; }
    }
    public class Liquidacion
    {
        public int Liq_id { get; set; }
        public string Liq_Nombre { get; set; }
        public int Liq_Periodo { get; set; }
        public int Liq_Til_Id { get; set; }
    }
    public class Lista_Liquidaciones
    {
        public List<Liquidacion> Lista_liquidaciones { get; set; }
    }
    public class Cabecera_Recibo
    {
        public string Leg_Apellido { get; set; }
        public string Leg_Nombres { get; set; }
        public byte[] Leg_Foto { get; set; }
        public string Cat_Abrev { get; set; }
        public string Liq_Nombre { get; set; }
        public string Uni_Nombre { get; set; }
        public Int64 Leg_DNI { get; set; }
        public decimal Total_Haber { get; set; }
        public decimal Total_Descuentos { get; set; }
        public decimal Total_Neto { get; set; }
        public string Liq_Observaciones { get; set; }
    }
    public class Datos_Legajo
    {
        public string Leg_Apellido { get; set; }
        public string Leg_Nombres { get; set; }
        public byte[] Leg_Foto { get; set; }
        public string Cat_Abrev { get; set; }
        public string Tip_Nombre { get; set; }
        public string Res_Nombre { get; set; }
        public Int64 Leg_DNI { get; set; }
        public string Leg_mail { get; set; }
        public string Leg_celular { get; set; }
        public Boolean Leg_Permite_Foto { get; set; }
    }
        public class Renglon_Recibo
    {
        public string Con_Codigo { get; set; }
        public string Con_Nombre { get; set; }
        public decimal Renglon_Haber { get; set; }
        public decimal Renglon_Descuento { get; set; }
    }
    public class Recibo_Renglones
    {
        public List<Renglon_Recibo> Recibo_renglones { get; set; }
    }
    public class MActualizaPasswordDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string PasswordActual { get; set; }
        public string PasswordNueva { get; set; }
    }
    public class MTraePrestamosSolicitadosDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public Int64 DNI { get; set; }
        public List<MPrestamosSolicitadosDTO> Prestamos { get; set; }
    }
    public class MPrestamosSolicitadosDTO
    {
        public int Id { get; set; }
        public Int64 DNI { get; set; }
        public Decimal ImporteSolicitado { get; set; }
        public Decimal ImporteDisponible { get; set; }
        public DateTime FechaHoraSolicitado { get; set; }
        public DateTime FechaHoraAprobado { get; set; }
        public string AprobadoPor { get; set; }
        public string CodigoUnidad { get; set; }
    }
    public class MEnviaOpcionesCrediticiasDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int PrestamoId { get; set; }
        public List<MOpcionesCrediticiasDTO> OpcionesCrediticias { get; set; }
    }
    public class MOpcionesCrediticiasDTO
    {
        public int CantidadCuotas { get; set; }
        public Decimal ImporteCuota { get; set; }
        public Decimal ImportePrestado { get; set; }
    }
    public class MTraePrestamosAprobadosDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public Int64 DNI { get; set; }
        public List<MPrestamosAprobadosDTO> Prestamos { get; set; }
    }
    public class MPrestamosAprobadosDTO
    {
        public int Id { get; set; }
        public int CantidadCuotas { get; set; }
        public Decimal ImportePrestamo { get; set; }
        public Decimal ImporteCuota { get; set; }
        public string CBU { get; set; }
        public DateTime FechaHoraAprobado { get; set; }
        public string CodigoUnidad { get; set; }
        public Int64 DNI { get; set; }
    }
    public class MEnviaComprobanteFondosTransferidosDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int PrestamoId { get; set; }
        public string Comprobante { get; set; }
        public string NumeroConvenioEntidad { get; set; }
        public string Observaciones { get; set; }
        public string NumeroConvenioEntidadCuotaSocial { get; set; }
    }
    public class MTraeLegajoElectronicoDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int PrestamoId { get; set; }
        public string LegajoElectronico { get; set; }
    }
    public class MEstadoPrestamoDTO
    {
        public string UAT { get; set; }
        public int PrestamoCGEId { get; set; }
        public int EstadoId { get; set; }
        public DateTime? FechaAnulado { get; set; }
        public decimal Capital { get; set; }
        public decimal MontoCuota { get; set; }
        public int CantidadCuotas { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
    }
    public class MActualizaLegajoEntidadDTO
    {
        public string UAT { get; set; }
        public int PrestamoCGEId { get; set; }
        public byte[] LegajoEntidad { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
    }
    public class MConfirmaOpcionCrediticiaDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int Token { get; set; }
        public int PrestamoId { get; set; }
        public decimal MontoCuota { get; set; }
        public int CantidadCuotas { get; set; }
        public decimal MontoPrestado { get; set; }
    }
    public class MEnviaTokenPrestamoDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int PrestamoId { get; set; }
        public int Token { get; set; }
    }
    public class MTraeListaUnidadesDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int ProvinciaId { get; set; }
        public List<MListaUnidadesDTO> Unidades { get; set; }
    }
    public class MListaUnidadesDTO
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
    }
    public class MTraeListaGradosDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int ProvinciaId { get; set; }
        public List<MListaGradosDTO> Grados { get; set; }
    }
    public class MListaGradosDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class MTraeListaProvinciasDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<MListaProvinciasDTO> Provincias { get; set; }
    }
    public class MListaProvinciasDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class MEnviaOpcionesConfirmadasDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int PrestamoId { get; set; }
        public int CantidadCuotas { get; set; }
        public Decimal ImporteCuota { get; set; }
        public Decimal ImportePrestado { get; set; }
        public Decimal ImporteCuotaSocial { get; set; }
        public byte[] FirmaOlografica { get; set; }
        public decimal ImporteAmpliacion { get; set; }
        public int Token { get; set; }
        public byte[] LegajoEntidad { get; set; }
    }
    public class MSolicitaPrestamoDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int EntidadId { get; set; }
        public Int64 DNI { get; set; }
        public decimal ImporteSolicitado { get; set; }
        public int CantidadCuotas { get; set; }
        public decimal MontoCuota { get; set; }
        public bool AyudaEconomica { get; set; }
        public decimal MontoCuotaAmpliado { get; set; }
        public decimal MontoDisponible { get; set; }
        public decimal RetribucionMensual { get; set; }
        public int TipoPrestamoId { get; set; }
        public byte[] FotoDNIAnverso  { get; set; }
        public byte[] FotoDNIReverso { get; set; }
        public byte[] FotoSosteniendoDNI { get; set; }
        public byte[] LegajoElectronico { get; set; }
        public byte[] FirmaOlografica { get; set; }
        public int PrestamoCGEId { get; set; }
        public List<MPrecancelacionesDTO> Precancelaciones { get; set; }
        public string Categoria { get; set; }
        public string Unidad { get; set; }
        public string Domicilio { get; set; }
    }
    public class MSolicitaPrestamoAMFAYSDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int EntidadId { get; set; }
        public Int64 DNI { get; set; }
        public decimal ImporteSolicitado { get; set; }
        public int CantidadCuotas { get; set; }
        public decimal MontoCuota { get; set; }
        public decimal MontoCuotaAmpliado { get; set; }
        public decimal MontoDisponible { get; set; }
        public decimal RetribucionMensual { get; set; }
        public int TipoPrestamoId { get; set; }
        public string CBU { get; set; }
        public byte[] FotoDNIAnverso { get; set; }
        public byte[] FotoDNIReverso { get; set; }
        public byte[] FotoSosteniendoDNI { get; set; }
        public byte[] LegajoElectronico { get; set; }
        public byte[] FirmaOlografica { get; set; }
        public int PrestamoCGEId { get; set; }
        public List<MPrecancelacionesDTO> Precancelaciones { get; set; }
    }

    public class ConceptosExcluyentes
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public virtual List<ConceptosExcluyentesRenglones> Renglones { get; set; }
    }

    public class ConceptosExcluyentesRenglones
    {
        public int Id { get; set; }
        public virtual ConceptosHaberes Concepto { get; set; }
        public virtual ConceptosExcluyentes Cabecera { get; set; }
    }
    public class MResetTestingDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
    }
    public class MAnulaPrestamoDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int PrestamoId { get; set; }
    }
    public class MTraeDisponibleDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string TipoPersona { get; set; }
        public int DNI { get; set; }
        public decimal Disponible { get; set; }
        public decimal DisponibleAyudaEconomica { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public bool TienePrestamos { get; set; }
        public List<MPrecancelacionesDTO> Precancelaciones { get; set; }
    }
    public class MDatosPersonaDTO
    {
        public Int64 CUIL { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public int DNI { get; set; }
        public int NOU { get; set; }
        public string eMail { get; set; }
        public string Celular { get; set; }
        public string Categoria { get; set; }
        public string Unidad { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public DateTime FechaIngreso { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string UAT { get; set; }
        public int Token { get; set; }
        public string TipoPersona { get; set; }
        public string TipoDocumento { get; set; }
        public string Sexo { get; set; }
        public string Genero { get; set; }
        public string Nacionalidad { get; set; }
        public string EstadoCivil { get; set; }
    }
    public class MTraeDatosCampanaDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int ProvinciaId { get; set; }
        public int UnidadId { get; set; }
        public int GradoId { get; set; }
        public decimal MinimoDisponible { get; set; }
        public decimal MaximoDisponible { get; set; }
        public int CantidadProvincias { get; set; }
        public int CantidadUnidades { get; set; }
        public List<MCampanaRenglonesDTO> Renglones { get; set; }
    }
    public class MCampanaRenglonesDTO
    {
        public Int64 DNI { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string eMail { get; set; }
        public string Celular { get; set; }
        public decimal Disponible { get; set; }
        public decimal ImporteMaximo { get; set; }
        public int UnidadId { get; set; }
        public int ProvinciaId { get; set; }
        public string Unidad { get; set; }
        public string Provincia { get; set; }
        public string TipoPersona { get; set; }
    }
    public class TiposSituacionesEspeciales
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Porcentaje { get; set; }
        public decimal PorcentajeHaber { get; set; }
        public decimal PorcentajeSuplementos { get; set; }
        public bool CorrespondeIAF { get; set; }
        public bool NoLiquida { get; set; }
    }
    public class MTraeListarPersonasDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public Int64 DNI { get; set; }
        public List<MPersonasRenglonesDTO> Renglones { get; set; }
    }
    public class MPersonasRenglonesDTO
    {
        public Int64 DNI { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public int Id { get; set; }
        public string TipoPersona { get; set; }
    }
    public class MDatosBajasDTO
    {
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public int DNI { get; set; }
        public string Categoria { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string TipoPersona { get; set; }
        public string TipoBaja { get; set; }
        public DateTime? Baja { get; set; }
        public string UAT { get; set; }
        public string Telefono { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Mail { get; set; }
        public string UltimoHaber { get; set; }
    }
    public class MDatosScoringDTO
    {
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string UAT { get; set; }
        public int DNI { get; set; }
        public string Categoria { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string TipoPersona { get; set; }
        public byte[] Foto { get; set; }
        public bool Quiebra { get; set; }
        public DateTime? Baja { get; set; }
        public decimal Embargos { get; set; }
        public bool SituacionEspecial { get; set; }
        public decimal OtrosPrestamos { get; set; }
        public decimal Disponible { get; set; }
        public string Telefono { get; set; }
        public string Mail { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public int Puntaje { get; set; }
        public string UltimaLiquidacion { get; set; }
        public DateTime? FechaUltimoRecibo { get; set; }
        public DateTime? FechaBajaActualizada { get; set; }
        public string CBU {  get; set; }
    }
    public class MDatosDisponiblesDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string UAT { get; set; }
        public List<ListaDisponiblesDTO> Lista { get; set; }
    }
    public class ListaDisponiblesDTO
    {
        public Int64 Id { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public int DNI { get; set; }
        public string Categoria { get; set; }
        public string TipoPersona { get; set; }
        public bool Quiebra { get; set; }
        public DateTime? Baja { get; set; }
        public decimal Embargos { get; set; }
        public bool SituacionEspecial { get; set; }
        public decimal OtrosPrestamos { get; set; }
        public decimal Disponible { get; set; }
        public string Telefono { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Mail { get; set; }
        public string UltimaLiquidacion { get; set; }
    }
    public class MDatosScoringDTOConsulta
    {
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string UAT { get; set; }
        public int DNI { get; set; }
        public string Categoria { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string TipoPersona { get; set; }
        public string Foto { get; set; }
        public bool Quiebra { get; set; }
        public string Baja { get; set; }
        public decimal Embargos { get; set; }
        public bool SituacionEspecial { get; set; }
        public decimal OtrosPrestamos { get; set; }
        public decimal Disponible { get; set; }
        public string Telefono { get; set; }
        public string Mail { get; set; }
        public int Puntaje { get; set; }
    }
    public class MTraeDatosCumpleanosDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public DateTime Fecha { get; set; }
        public int CantidadProvincias { get; set; }
        public int CantidadUnidades { get; set; }
        public List<MCumpleanosRenglonesDTO> Renglones { get; set; }
    }
    public class MCumpleanosRenglonesDTO
    {
        public Int64 DNI { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string eMail { get; set; }
        public string Celular { get; set; }
        public string Unidad { get; set; }
        public string Provincia { get; set; }
        public string TipoPersona { get; set; }
    }
    public class MTraePrecancelacionesDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public Int64 DNI { get; set; }
        public List<MPrecancelacionesDTO> Precancelaciones { get; set; }
    }
    public class MPrecancelacionesDTO
    {
        public int PrestamoId { get; set; }
        public string Entidad { get; set; }
        public string NumeroConvenio { get; set; }
        public decimal ImporteCuota { get; set; }
        public bool Precancelar { get; set; }
    }
    public class MPrestamosTransferidosDTO
    {
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string UAT { get; set; }
        public int CantidadTransferido { get; set; }
        public decimal ImporteTransferido { get; set; }
    }
}