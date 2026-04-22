using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Commons;
using System.Data;

namespace DAL.Models
{
    public class ListaDescuentos
    {
        public int Id { get; set; }
        public string NombreLiquidacion { get; set; }
        public int CodigoConcepto { get; set; }
        public int CantidadRegistros { get; set; }
        public decimal Solicitado { get; set; }
        public decimal Descontado { get; set; }
        public decimal Rechazado { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; }
    }
    public class Nota
    {
        public string NotaPDF { get; set; }
    }

    public class MTraeMisPrestamosDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public virtual List<MPrestamos> Prestamos { get; set; }
    }
    public class MPrestamos
    {
        public int Id { get; set; }
        public string Entidad { get; set; }
        public decimal Montosolicitado { get; set; }
        public string Tipo { get; set; }
        public decimal MontoAprobado { get; set; }
        public int CuotasAprobadas { get; set; }
        public string Estado { get; set; }
        public bool Anulado { get; set; }

    }
    public class MAgregaLibreDeudaDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public DateTime? Fecha { get; set; }
        public byte[] Firma { get; set; }
        public string Observaciones { get; set; }
    }
    public class MCancelaibreDeudaDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int Id { get; set; }
    }
    public class MTraeLibreDeudaDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public virtual List<MLibreDeudaDTO> Certificados { get; set; }
    }
    public class MLibreDeudaDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; }
        public byte[] Certificado { get; set; }
    }
    public class MTraeBibliotecaDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public bool DIR { get; set; }
        public bool AYR { get; set; }
        public bool MAC { get; set; }
        public bool PON { get; set; }
        public bool REG { get; set; }
        public bool PAT { get; set; }
        public string Mensaje { get; set; }
        public virtual List<MBibliotecaDTO> Biblioteca { get; set; }
    }
    public class MTraeTiposBibliotecaDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public virtual List<TiposBibliotecaDTO> Tipos { get; set; }
        public string Mensaje { get; set; }
    }
    public class MAgregaBibliotecaDTO
    {
        public string UAT { get; set; }
        public int Id { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public DateTime? Fecha { get; set; }
        public string Descripcion { get; set; }
        public int TipoId { get; set; }
        public string FileName { get; set; }
        public byte[] Archivo { get; set; }
    }
    public class TiposBibliotecaDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class MTraeOtemBibliotecaDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public int Id { get; set; }
        public byte[] Archivo { get; set; }
        public int TipoId { get; set; }
        public string Descripcion { get; set; }
        public DateTime? Fecha { get; set; }
        public string Mensaje { get; set; }
        public string FileName { get; set; }
    }
    public class MBibliotecaDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; }
        public string Tipo { get; set; }
        public string Titulo { get; set; }
        public string TipoCodigo { get; set; }
        public string NombreArchivo{  get; set; }
    }

}
