using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Twilio.Rest.Events.V1.Sink;
using Twilio.TwiML.Voice;

namespace DAL.Models
{
    public class LoginModel
    {
        public bool resultado { get; set; }
        public string session_id { get; set; }
        public string oerror { get; set; }
    }
    public class Login
    {
        public Int64 Usu_DNI { get; set; }
        public string Usu_password { get; set; }
        public string Mut_uat { get; set; }
        public string Push_Id { get; set; }
        public string Device_Id { get; set; }
        public int status { get; set; }
        public string mensaje { get; set; }
    }
    public class MLoginDTO
    {
        public Int64 DNI { get; set; }
        public string Password { get; set; }
        public string Token { get; set; }
        public string UAT { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public bool OperadorIA { get; set; }
        public bool AsistenteIAHumanoEnabled { get; set; }
        public string GoogleAutenticator { get; set; }
        public bool AltaProvisoria { get; set; }
        public string Categoria { get; set; }
        public int PerfilId { get; set; }
        public string Unidad { get; set; }
        public string Mail { get; set; }
        public string Celular { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public bool PermiteVivienda { get; set; }
        public byte[] Foto { get; set; }
    }
    public class MLoginMAEDTO
    {
        public Int64 DNI { get; set; }
        public string Password { get; set; }
        public string Token { get; set; }
        public string UAT { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public bool PermiteAnexo1 { get; set; }
        public List<int> CodigoCF3 { get; set; }
        public string Categoria { get; set; }
        public int PerfilId { get; set; }
        public string Unidad { get; set; }
        public bool Confidencialidad { get; set; }
        public string UnidadCodigo { get; set; }
        public string DeviceId { get; set; }
        public string Mail { get; set; }
        public decimal Disponible { get; set; }
        public string Celular { get; set; }
        public string Foto { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<string> Sistemas { get; set; }
        public bool EsAdministrador { get; set; }
        public string GoogleAutenticator { get; set; }
    }
    public class MTraeDatosUsuarioDTO
    {
        public string UAT { get; set; }
        public string Apellido { get; set; }
        public int DNI { get; set; }
        public string Nombres { get; set; }
        public string Categoria { get; set; }
        public int CodigoCF3 { get; set; }
        public string CodigoUnidad { get; set; }
        public string Unidad { get; set; }
        public string DeviceId { get; set; }
        public bool EsMilitar { get; set; }
        public string FotoString { get; set; }
        public string GoogleAutenticator { get; set; }
        public string Mail { get; set; }
        public string Celular { get; set; }
        public string Telefono { get; set; }
        public byte[] Foto { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string LugarCobranza { get; set; }
    }
    public class TraeRecibosAlquilerDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<DTOReciboAlquiler> Lista { get; set; }
    }
    public class DTOReciboAlquiler
    {
        public int Id { get; set; }
        public string Periodo { get; set; }
        public byte[] Recibo { get; set; }
    }
    public class MGrabaConfidencialidadDTO
    {
        public string UAT { get; set; }
        public byte[] Firma { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
    }
    public class MateoTraeDatosPersonaDTO
    {
        public string Whatsapp { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public int DNI { get; set; }
        public string Categoria { get; set; }
        public DateTime? Consentimiento { get; set; }
        public string CodigoUnidad { get; set; }
        public string Unidad { get; set; }
        public string DeviceId { get; set; }
        public string Mail { get; set; }
        public string Celular { get; set; }
        public byte[] Foto { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int TipoPersonaId { get; set; }
        public string TipoPersonaNombre { get; set; }
        public string Token { get; set; }
        public string UltimoReciboURL {get;set;}
        public string CBU { get; set; }
    }
    public class MateoPreguntasFrecuentes
    {
        public int Id { get; set; }
        public string Pregunta { get; set; }
        public string Respuesta { get; set; }
        public DateTime? FechaHora { get; set; }
        public DateTime? Baja { get; set; }
        public int CantidadUsada { get; set; }
    }
    public class MensajesMateo
    { 
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public DateTime FechaHora { get; set; }
        public string TextoMensaje { get; set; }
        public DateTime? Leido { get; set; }
        public bool Causante { get; set; }
        public bool Operador { get; set; }
        public virtual Personas Origen { get; set; }
        public virtual MateoPreguntasFrecuentes MateoPreguntaFrecuente { get; set; }
        public DateTime? FechaHoraContestado { get; set; }
    }
    public class MateoTraeDisponibleDTO
    {
        public string Whatsapp { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public decimal Disponible { get; set; }
    }
    public class MateoTraeDatosPersonaTokenDTO
    {
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Password { get; set; }
        public int DNI { get; set; }
        public byte[] Foto { get; set; }
        public string FotoString { get; set; }  
        public string Categoria { get; set; }
        public string Unidad { get; set; }
        public string NombreUnidad { get; set; }
        public string Mail { get; set; }
        public string Celular { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string Token { get; set; }
        public string Email { get; set; }
        public DateTime? Consentimiento { get; set; }
        public bool TableroSimplificado { get; set; }
    }
    public class MateoGrabaMensajeDTO
    {
        public string TextoMensaje { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string DeviceId { get; set; }
    }
    public class MateoContestaMensajeDTO
    {
        public string TextoMensaje { get; set; }
        public int Status { get; set; }
        public int PreguntaFrecuenteId { get; set; }
        public string Mensaje { get; set; }
        public string DeviceId { get; set; }
        public int MensajeId { get; set; }
    }
    public class MateoEstadisticasDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string DeviceId { get; set; }
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public List<EstadisticasDTO> Lista { get; set; }
    }
    public class EstadisticasDTO
    {
        public DateTime? Fecha { get; set; }
        public int CantidadPreguntas { get; set; }
        public int CantidadRespuestas { get; set; }
        public int TiempoRespuestaPromedio { get; set; }
    }
    public class MateoTraeMensajesPendientesDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string DeviceId { get; set; }
        public List<MensajesMateoCabeceraDTO> Causantes {get;set; }
}
    public class MateoTraeMensajesPersonaDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string DeviceId { get; set; }
        public Int32 DNI { get; set; }
        public List<MensajesMateoDetalleDTO> Mensajes { get; set; }
    }
    public class MateoTraePreguntasRespuestasDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string DeviceId { get; set; }
        public List<PreguntasRespuestasDTO> Lista { get; set; }
    }
    public class MateoPreguntasRespuestasDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int Id { get; set; }
        public string DeviceId { get; set; }
        public string Pregunta { get; set; }
        public string Respuesta { get; set; }
    }
    public class PreguntasRespuestasDTO
    {
        public int Id { get; set; }
        public string Pregunta { get; set; }
        public string Respuesta { get; set; }
        public DateTime? FechaHora { get; set; }
    }
    public class MateoActivaAsistenteDTO
    {
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string DeviceId { get; set; }
        public bool ActivaAsistente { get; set; }
    }
    public class MensajesMateoCabeceraDTO
    {
        public int DNI { get; set; }
        public DateTime FechaHora { get; set; }
        public string Causante { get; set; }
        public string Unidad { get; set; }
        public string Categoria { get; set; }
        public int SinLeer { get; set; }
    }
    public class MensajesMateoDetalleDTO
    {
        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public string TextoMensaje { get; set; }
        public bool Causante { get; set; }
        public bool Operador { get; set; }  

    }
public class MateoTraeUltimoReciboTokenDTO
    {
        public string Password { get; set; }
        public int DNI { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int DNIPersona { get; set; }
        public byte[] UltimoRecibo { get; set; }
    }
    public class MateoTraeTiposPersonaTokenDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int SAF { get; set; }
        public string Tipo { get;set; }
        public List<MateoTraeTiposPersonaTokenListaDTO> Lista { get; set; }
        public bool NivelEjercito { get; set; }
    }
    public class MateoTraeTiposPersonaTokenListaDTO
    {
        public string Categoria { get; set; }
        public int Cantidad { get; set; }
        public decimal TotalRetribucion { get; set; }
        public decimal Porcentaje { get; set; }
    }
    public class MateoTraeDatosTiposPersonaTokenDTO
    {
        public string Password { get; set; }
        public int DNI { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string Tipo { get; set; }  
        public List<MateoTraeDatosTiposPersonaTokenListaDTO> Lista { get; set; }
        public bool NivelEjercito { get; set; }
    }
    public class MateoTraeDatosTiposPersonaTokenListaDTO
    {
        public string Unidad { get; set; }
        public string Grado { get; set; }
        public int DNI { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public decimal Bruto { get; set; }
        public decimal Descuentos { get; set; }
        public decimal Neto { get; set; }
    }
    public class MateoTraeDatosPobrezaTokenDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public decimal CanastaBasicax1 { get; set; }
        public decimal CanastaAlimentariax1 { get; set; }
        public decimal CanastaBasicax3 { get; set; }
        public decimal CanastaAlimentariax3 { get; set; }
        public decimal CanastaBasicax4 { get; set; }
        public decimal CanastaAlimentariax4 { get; set; }
        public decimal CanastaBasicax5 { get; set; }
        public decimal CanastaAlimentariax5 { get; set; }
        public int SAF { get; set; }
        public string Mensaje { get; set; }
        public List<MateoTraeDatosPobrezaTokenListaDTO> Lista { get; set; }
        public List<MateoTraeDatosPobrezaTokenListaPersonalDTO> ListaPersonal { get; set; }
        public bool NivelEjercito { get; set; }
        public int Tipo { get; set; }
    }
    public class MateoTraeDatosPobrezaTokenListaPersonalDTO
    {
        public string Tipo { get; set; }
        public string Grado { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Unidad { get; set; }
        public decimal Bruto { get; set; }
        public int GrupoFamiliar { get; set; }
    }
    public class MateoTraeDatosPobrezaTokenListaDTO
    {
        public string Tipo { get; set; }
        public int Efectivo { get; set; }
        public int Sobre { get; set; }
        public int Pobreza { get; set; }
        public int Indigencia { get; set; }
        public int FueraDeAnalisis { get; set; }
    }
    public class MateoTraeDatosQuiebrasTokenDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public int SAF { get; set; }
        public string Mensaje { get; set; }
        public List<MateoTraeDatosQuiebrasTokenListaDTO> Lista { get; set; }
        public List<MateoTraeDatosQuiebrasTokenListaPersonalDTO> ListaPersonal { get; set; }
        public bool NivelEjercito { get; set; }
        public int Tipo { get; set; }
    }
    public class MateoTraeDatosQuiebrasTokenListaPersonalDTO
    {
        public string Tipo { get; set; }
        public string Grado { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Unidad { get; set; }
    }
    public class MateoTraeDatosQuiebrasTokenListaDTO
    {
        public string Tipo { get; set; }
        public int Efectivo { get; set; }
        public int SinQuiebra { get; set; }
        public int ConQuiebra { get; set; }
    }
    public class MateoTraeUltimoReciboDTO
    {
        public string Whatsapp { get; set; }
        public byte[] Recibo { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
    }
    public class MateoTraeUltimo572DTO
    {
        public string Whatsapp { get; set; }
        public byte[] Formulario572 { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
    }
    public class MateoTraeUltimaDDJJDTO
    {
        public string Whatsapp { get; set; }
        public byte[] DDJJ { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
    }
    public class MLoginEntidadesDTO
    {
        public Int64 CUIT { get; set; }
        public string Password { get; set; }
        public string Token { get; set; }
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
    }
    public class MActualizaValoresPrestamoDTO
    {
        public decimal ImportePrestado { get; set; }
        public decimal ImporteCuota { get; set; }
        public int CantidadCuota { get; set; }
        public int PrestamoId { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string UAT { get; set; }
    }
    public class MRetrocedePrestamoDTO
    {
        public int PrestamoId { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string UAT { get; set; }
    }
}
