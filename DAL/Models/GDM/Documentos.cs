using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class DocumentosSubidaDTO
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
        public List<String> Dependientes { get; set; }
        public string NombreArchivo { get; set; }
        public string TokenDocumentoBase { get; set; }
    }
    public class CAPDTO
    {
        public int Id { get; set; }
        public string UAT { get; set; }
        public int CUITProveedor { get; set; }
        public string RazonSocial { get; set; }
        public DateTime Fecha { get; set; }
    }
    public class FirmantesFrecuentes
    {
        public int Id { get; set; }
        public virtual Personas Usuario { get; set; }
        public virtual Personas Firmante { get; set; }
        public string Cargo { get; set; }
        public DateTime? Baja { get; set; }
        public bool FirmaPropia { get; set; }
    }
    public class FirmantesDTO
    {
        public int Id { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Cargo { get; set; }
    }

    public class MisDocumentosDTO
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
        public string NombreArchivo { get; set; }
        public bool ConVistaPrevia { get; set; }
        public bool ConBinario { get; set; }
        public int EstadoId { get; set; }
        public string Estado { get; set; }
    }
    public class DocumentoBinarioDTO
    {
        public string UAT { get; set; }
        public int Id { get; set; }
        public byte[] Binario { get; set; }
        public byte[] QRFirmado { get; set; }
        public string NombreArchivo { get; set; }
        public string Token { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
    }
    public class FirmasDTO
    {
        public int Id { get; set; }
        public string UAT { get; set; }
        public string Token { get; set; }
        public long SolicitanteDNI { get; set; }
        public string Descripcion { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
    }
    public class FirmantesFrecuentesDTO
    {
        public string UAT { get; set; }
        public string Token { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<FirmanteFrecuenteDTO> Firmantes { get; set; }
    }

    public class FirmanteFrecuenteDTO
    {
        public Int64 Id { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Cargo { get; set; }
        public Int64 DNI { get; set; }
    }
    public class TiposDocumentosDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }

    public class DocumentosDependientes
    {
        public int Id { get; set; }
        public virtual Documentos Cabecera { get; set; }
        public virtual Documentos DocumentoDependiente { get; set; }
    }
}