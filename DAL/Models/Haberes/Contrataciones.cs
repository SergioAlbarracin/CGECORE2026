using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Commons;
using System.Data;

namespace DAL.Models
{
    public class TiposContrataciones
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class TiposOrdenesCompra
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class ActosContractuales
    {
        public int Id { get; set; }
        public virtual SAF SAF { get; set; }
        public DateTime FechaAdjudicacion { get; set; }
        public string Objeto { get; set; }
        public virtual TiposContrataciones TipoContratacion { get; set; }
        public int Numero { get; set; }
        public int Ejercicio { get; set; }
        public string BAPIN { get; set; }
    }

    public class OrdenesCompraCabecera
    {
        public int Id { get; set; }
        public virtual Proveedores Proveedor { get; set; }
        public int Numero { get; set; }
        public int Ejercicio { get; set; }
        public decimal Importe { get; set; }
        public virtual ActosContractuales ActoContractual { get; set; }
        public virtual SAF SAF { get; set; }
        public virtual TiposOrdenesCompra TipoOrdenCompra { get; set; }
        public DateTime Fecha { get; set; }
    }
    public class MTraeTiposContratacionesDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<TiposContrataciones> TiposContrataciones { get; set; } 
    }
    public class MTraeTiposOrdenesCompraDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<TiposOrdenesCompra> TiposOrdenesCompra { get; set; }
    }
    public class MTraeTiposDocumentoValidacionDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<TiposDocumentoValidacionDTO> TiposDocumentoValidacion { get; set; }
    }
    public class TiposDocumentoValidacionDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string ParametrosValidacion { get; set; }
    }
    public class MTraeArchivosTiposDocumentoValidacionDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int TipoId { get; set; }
        public List<ArchivosTiposDocumentoValidacionDTO> ArchivosTiposDocumentoValidacion { get; set; }
    }
    public class ArchivosTiposDocumentoValidacionDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class MTraeEquiposValidacionDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<EquiposValidacionDTO> EquiposValidacion { get; set; }
    }
    public class EquiposValidacionDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class MTraeProveedoresDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<Proveedores> Proveedores { get; set; }
    }
    public class MTraeSAFDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<SAFDTO> SAF { get; set; }
    }
    public class MTraeContratacionesDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string BAPIN { get; set; }
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public List<ActosContractuales> Contrataciones { get; set; }
    }
    public class MTraeOrdenesCompraDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string Proveedor { get; set; }
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public List<OrdenesCompraCabecera> OrdenesCompra { get; set; }
    }
}
