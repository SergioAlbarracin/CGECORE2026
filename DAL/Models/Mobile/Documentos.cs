using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.EntityFrameworkCore.Query.ExpressionTranslators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Documentos
    {
        public int Id { get; set; }
        public virtual Personas Origen { get; set; }
        public string Descripcion { get; set; }
        public string NombreArchivo { get; set; }
        public DateTime FechaHoraOrigen { get; set; }
        public byte[] QR { get; set; }
        public byte[] Documento { get; set; }
        public virtual TiposDocumentos TipoDocumento { get; set; }
        public string Token { get; set; }
        public virtual List<DocumentosFirmas> Firmas { get; set; }
        public DateTime? Baja { get; set; }
        public string TokenDocumentoBase { get; set; }
    }
    public class DocumentosFirmas
    {
        public int Id { get; set; }
        public DateTime Solicitada { get; set; }
        public DateTime? Firmada { get; set; }
        public DateTime? Rechazada { get; set; }
        public virtual UAT UATFirma { get; set; }
        public virtual Personas SolicitaFirma { get; set; }
        public virtual Personas Firmante { get; set; }
        public byte[] QRFirma { get; set; }
        public string TokenFirma { get; set; }
        public virtual Documentos Documento { get; set; }
        public DateTime? Baja { get; set; }
    }
    public class TiposDocumentos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class DocumentosDTO
    {
        public int Id { get; set; }
        public int DocumentoId { get; set; }
        public string Solicitante { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaHoraOrigen { get; set; }
        public DateTime? FechaHoraFirmado { get; set; }
        public DateTime? FechaHoraRechazado { get; set; }
        public string TipoDocumento { get; set; }
        public byte[] QRFirmado { get; set; }
        public string TokenFirmado { get; set; }
        public string TokenDocumento { get; set; }
        public bool ConVistaPrevia { get; set; }
        public bool ConBinario { get; set; }
    }
    public class DocumentosSubidaDTO2
    {
        public int Id { get; set; }
        public string UAT { get; set; }
        public string Descripcion { get; set; }
        public byte[] QR { get; set; }
        public byte[] Documento { get; set; }
        public int TipoDocumentoId { get; set; }
        public string Token { get; set; }
        public Int64 DNIFirmante { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
    }
    public class FirmasDTO2
    {
        public int Id { get; set; }
        public string UAT { get; set; }
        public string Token { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public long SolicitanteDNI { get; set; }
        public string Descripcion { get; set; }
    }
    public class FirmarDTO2
    {
        public int Id { get; set; }
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
    }

    public class SolicitarFirmaDTO2
    {
        public int Id { get; set; }
        public string UAT { get; set; }
        public int FirmanteDNI { get; set; }
        public string Descripcion { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string Token { get; set; }
    }
    public class FirmasDocumentoDTO
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public virtual List<FirmasDocumentoRenglonesDTO> Renglones { get; set; }
    }

    public class FirmaDocumentoDTO
    {
        public int Id { get; set; }
        public int DocumentoId { get; set; }
        public DateTime Solicitado { get; set; }
        public DateTime? Firmado { get; set; }
        public DateTime? Rechazado { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string ApellidoSolicitante { get; set; }
        public string NombresSolicitante { get; set; }
        public byte[] FotoSolicitante { get; set; }
        public byte[] Foto { get; set; }
        public byte[] QR { get; set; }
        public string Token { get; set; }
    }
    public class DocumentoBinarioDTO2
    {
        public string UAT { get; set; }
        public int Id { get; set; }
        public string Token { get; set; }
        public byte[] Binario { get; set; }
        public byte[] QRFirmado { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
    }
    public class TiposDocumentosDTO2
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class MTraeDocumentosDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<MDocumentos> Documentos { get; set; }
    }
    public class MDocumentos
    {
        public Int64 Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; }
        public string Descripcion { get; set; }
        public DateTime? Firmado { get; set; }
    }
    public class MFirmasDocumentoDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string Token { get; set; }
        public List<MMisFirmas> FirmasDocumento { get; set; }
    }
    public class MDocumentoDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public Int64 Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; }
        public string Descripcion { get; set; }
        public DateTime? Firmado { get; set; }
        public byte[] Binario { get; set; }
        public string Token { get; set; }
    }
    public class MFirmaDocumentoDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string TokenDocumento { get; set; }
    }
    public class MTraeMisFirmasDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int EstadoSolicitado { get; set; }
        public List<MMisFirmas> MisFirmas { get; set; }
    }
    public class GeneraDocumentoConFirmaDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public byte[] Documento { get; set; }
        public int TipoDocumentoId { get; set; }
        public string Descripcion { get; set; }
        public int DNIFirma { get; set; }
        public string TokenDocumento { get; set; }
        public bool EnviaMail { get; set; }
        public byte[] QR { get; set; }
    }
    public class MMisFirmas
    {
        public Int64 Id { get; set; }
        public string Solicitante { get; set; }
        public string Firmante { get; set; }
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; }
        public string Descripcion { get; set; }
        public DateTime? FechaFirmado { get; set; }
        public bool Firmado { get; set; }
        public byte[] QR { get; set; }
        public byte[] FotoSolicitante { get; set; }
        public byte[] FotoFirmante { get; set; }
        public string DNIFirmante { get; set; }
        public string DNISolicitante { get; set; }
        public String TokenDocumento { get; set; }
    }
    public class MTraeNovedadesDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<MNovedad> Novedades { get; set; }
    }
    public class MNovedad
    {
        public Int64 Id { get; set; }
        public string Titulo { get; set; }
        public DateTime Fecha { get; set; }
        public string Texto { get; set; }
        public byte[] Imagen { get; set; }
    }
    public class MTraeAFIPDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<MAFIPDTO> AFIP { get; set; }
    }
    public class MTraeBinarioAFIPDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int Tipo { get; set; }
        public int Id { get; set; }
        public byte[] Binario { get; set; }
    }
    public class MAFIPDTO
    {
        public Int64 Id { get; set; }
        public string Titulo { get; set; }
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; }
        public int Tipo { get; set; }
    }
    public class MTraeNotificacionesDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<MNotificaciones> Notificaciones { get; set; }
    }
    public class MNotificaciones
    {
        public Int64 Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public bool TomaConocimiento { get; set; }
        public DateTime Vencimiento { get; set; }
    }
    public class MGrabaAvisoVisto
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int AvisoId { get; set; }
    }
    public class MAgregaAvisoDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public int Id { get; set; }
        public string Mensaje { get; set; }
        public DateTime Fecha { get; set; }
        public int AvisoId { get; set; }
        public bool Persiste { get; set; }
        public bool SoloMensaje { get; set; }
        public byte[] Archivo1 { get; set; }
        public byte[] Archivo2 { get; set; }
        public string Color { get; set; }
        public string NombreArchivo1 { get; set; }
        public string NombreArchivo2 { get; set; }
        public string Titulo { get; set; }
        public DateTime Vencimiento { get; set; }
        public string Texto { get; set; }
    }
    public class DenuncuaDebito
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public DateTime? FechaDebito { get; set; }
        public decimal Monto { get; set; }
        public string Descripcion { get; set; }
        public byte[] Imagen { get; set; }
    }
    public class MDenunciaDebitoDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public DateTime? FechaDebito { get; set; }
        public decimal Monto { get; set; }
        public string Descripcion { get; set; }
        public byte[] Imagen { get; set; }
    }
    public class MLiquidaHaberes
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int LiquidacionId { get; set; }
        public int Desde { get; set; }
        public int Hasta { get; set; }
    }
    public class MLiquidaGanancias
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int LiquidacionId { get; set; }
        public List<string> Cuil { get; set; }
    }
    public class MListaUnidades
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<MUnidades> Unidades { get; set; }
    }
    public class MUnidades
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
    }
    public class TraePersonasDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string TextoABuscar { get; set; }
        public List<ListaPersonasDTO> Personas { get; set; }
    }
    public class ListaPersonasDTO
    {
        public Int64 Id { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Categoria { get; set; }
        public string Unidad { get; set; }
        public Int64 DNI { get; set; }
    }
    public class MListaCategorias
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<MCategorias> Categorias { get; set; }
    }
    public class TraeMAPEADTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<ListaMAPEADTO> Lista { get; set; }
    }

    public class ListaMAPEADTO
    {
        public int CodigoUnidad { get; set; }
        public string DescripcionUnidad { get; set; }
        public int Inciso { get; set; }
        public decimal CreditoVigente { get; set; }
        public int CodigoCentralizada { get; set; }
        public string DescripcionCentralizada { get; set; }
    }
    public class MCategorias
    {
        public int Id { get; set; }
        public string Abreviatura { get; set; }
        public string Nombre { get; set; }
    }
    public class MListaPersonalActivo
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<MPersonalActivo> PersonalAtivo { get; set; }
    }
    public class MPersonalActivo
    {
        public Int64 Id { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public Int64 DNI { get; set; }
        public int CategoriaId { get; set; }
        public int UnidadId { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string TipoPersona { get; set; }
    }
}