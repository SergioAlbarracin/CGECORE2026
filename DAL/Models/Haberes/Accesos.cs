using System;
using System.Collections.Generic;
using DAL.Services;

namespace DAL.Models
{
    public class EnrolamientoDTO
    {
        public Int64 Id { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public int EstadoId { get; set; }
        public string Estado { get; set; }
        public string DNI { get; set; }
        public string Categoria { get; set; }
        public string Unidad { get; set; }
        public string NOU { get; set; }
    }

    public class AccesosDTO
    {
        public int Id { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string FechaHora { get; set; }
        public string FechaOrden { get; set; }
        public string Puesto { get; set; }
        public string Unidad { get; set; }
        public string Estado { get; set; }
        public int EstadoId { get; set; }
        public string DNI { get; set; }
        public string Categoria { get; set; }
    }

    public class Accesos
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public virtual Puestos Puesto { get; set; }
        public virtual TiposAccesos TipoAcceso { get; set; }
        public string Coordenadas { get; set; }
        public bool ValidadoPorGPS { get; set; }
        public DateTime FechaHora { get; set; }
        public string Observaciones { get; set; }
        public virtual UAT UATPuesto { get; set; }
        public string Estado()
        {
            if (Coordenadas == null)
            {
                return "Manual";
            }
            else if (ValidadoPorGPS==false)
            {
                return "Invalido";
            }
            else
            {
                return "Valido";
            }
        }
        public int EstadoId()
        {
            if (Coordenadas == null)
            {
                return 1;
            }
            else if (ValidadoPorGPS == false)
            {
                return 2;
            }
            else
            {
                return 3;
            }
        }
    }
    public class TiposAccesos
    {
        public int Id { get; set; }
        public String Nombre { get; set; }
    }
    public class Puestos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public virtual Unidades Unidad { get; set; }
        public virtual TipoPuesto Tipo { get; set; }
        public string Coordenadas { get; set; }
        public virtual List<PuestosCodigos> PuestoCodigos { get; set; } = new List<PuestosCodigos>();
        public DateTime? FechaBaja { get; set; }

    }
    public class PuestosDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Tipo { get; set; }
    }

    public class TipoPuesto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }

    public class PuestosCodigos
    {
        public int Id { get; set; }
        public virtual Puestos Puesto { get; set; }
        public DateTime ValidoDesde { get; set; }
        public DateTime ValidoHasta { get; set; }
        public string HashQR { get; set; }
        public byte[] Imagen { get; set; }
        public string ObtenerImageSrc()
        {
            return ImagesService.ObtenerImgSrc(Imagen);
        }
    }
}