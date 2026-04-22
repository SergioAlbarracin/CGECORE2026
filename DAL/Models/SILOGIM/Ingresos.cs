using DAL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Principal;

namespace DAL.Models
{
    public class Proveedores
    {
        public int Id { get; set; }
        public string RazonSocial { get; set; }
        public string CUIT { get; set; }
        public string Domicilio { get; set; }
        public string Localidad { get; set; }
        public string eMail { get; set; }
        public string Telefonos { get; set; }
          
    }
    public class OrdenesCompra
    {
        public int Id { get; set; }
        public string Numero { get; set; }
        public DateTime Fecha { get; set; }
        public virtual Proveedores Proveedor { get; set; }
        public virtual SAF SAF { get; set; }
    }
    public class OrdenesCompraRenglones
    {
        public int Id { get; set; }
        public virtual OrdenesCompra OrdenCompra {get; set; }
        public virtual Efectos Efecto { get; set; }
        public int NumeroRenglon { get; set; }
        public string Observaciones{ get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
    public class OrigenesIngresos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class Ingresos
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public virtual Unidades Unidad { get; set; }
        public virtual OrigenesIngresos Origen { get; set; }
        public virtual OrdenesCompra OrdenCompra { get; set; }
        public virtual Proveedores Proveedor { get; set; }
        public DateTime? Confirmacion { get; set; }
        public string Descripcion { get; set; }
        public string TokenDocumento { get; set; }
        public virtual List<IngresosRenglones> Renglones { get; set; }
        public byte[] Binario { get; set; }
        public byte[] QRDocumento { get; set; }
    }
    public class IngresosDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Origen { get; set; }
        public string Proveedor { get; set; }
        public string Descripcion { get; set; }
        public int CantidadRenglones { get; set; }
    }
    public class IngresosRenglones
    {
        public int Id { get; set; }
        public int NumeroRenglon { get; set; }
        public virtual OrdenesCompraRenglones OrdenCompraRenglon { get; set; }
        public virtual Ingresos IngresoCabecera { get; set; }
        public virtual Efectos Efecto { get; set; }
        public decimal CantidadPrevista { get; set; }
        public decimal CantidadIngresada { get; set; }
        public virtual DepositosSectores DepositoSector { get; set; }
        public decimal PrecioUnitario { get; set; }
        public string Descripcion { get; set; }
        public virtual Inventario Inventario { get; set; }
    }
    public class IngresosRenglonesDTO
    {
        public int Id { get; set; }
        public int NumeroRenglon { get; set; }
        public string ClaseItem { get; set; }
        public decimal CantidadIngresada { get; set; }
        public string DepositoSector { get; set; }
        public decimal PrecioUnitario { get; set; }
        public string Descripcion { get; set; }
    }
    public class IngresosDocumentos
    {
        public int Id { get; set; }
        public virtual Ingresos IngresoCabecera { get; set; }
        public string TokenDocumento { get; set; }
        public string Descripcion { get; set; }
        public string NombreArchivo { get; set; }
        public byte[] Binario { get; set; }
        public virtual TipoDocumentoIngreso Tipo { get; set; }
    }
    public class IngresosDocumentosDTO
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public string Tipo { get; set; }
    }
    public class TipoDocumentoIngreso
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class EstadosCRE
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }

    public class ProcesoCRE
    {
        public int Id { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFinal { get; set; }
        public virtual EstadosCRE Estado { get; set; }
        public virtual Ingresos Ingreso { get; set; }
        public string TokenDocumento { get; set; }
    }
    public class ProcesoCRERenglones
    {
        public int Id { get; set; }
        public virtual IngresosRenglones Renglon { get; set; }
        public decimal CantidadAprobada { get; set; }
        public string Observaciones { get; set; }
        public virtual Inventario Inventario { get; set; }
    }
}
