using DAL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Principal;

namespace DAL.Models
{
    public class OrdenTransferencia
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public virtual Unidades Promotor { get; set; }
        public virtual Unidades Ejecutor { get; set; }
        public virtual Unidades Receptor { get; set; }
        public string Observaciones { get; set; }
        public string TokenDocumento { get; set; }
          
    }
    public class OrdenTransferenciaRenglones
    {
        public int Id { get; set; }
        public virtual Efectos Efecto { get; set; }
        public decimal Cantidad { get; set; }
        public string Observaciones { get; set; }
        public virtual Inventario Inventario { get; set; }
    }
    public class OrdenesCarga
    {
        public int Id { get; set; }
        public virtual OrdenTransferencia OrdenTransferencia {get; set; }
        public DateTime Fecha { get; set; }
        public string DescripcionTransporte { get; set; }
        public string TokenDocumento { get; set; }
        public string Observaciones{ get; set; }
    }
    public class OrdenesCargaRenglones
    {
        public int Id { get; set; }
        public virtual OrdenesCarga OrdenCarga { get; set; }
        public virtual OrdenTransferenciaRenglones Renglon { get; set; }
        public virtual DepositosSectores DepositoSector { get; set; }
        public virtual Efectos Efecto { get; set; }
        public decimal Cantidad { get; set; }
        public virtual Inventario Inventario { get; set; }
    }
    public class OrdenesRecepcion
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public virtual OrdenesCarga OrdenCarga { get; set; }
        public string Descripcion { get; set; }
        public string TokenDocumento { get; set; }
    }
    public class OrdenesRecepcionRenglones
    {
        public int Id { get; set; }
        public virtual OrdenesCargaRenglones OrdenCargaRenglon { get; set; }
        public virtual Efectos Efecto { get; set; }
        public decimal CantidadPrevista { get; set; }
        public decimal CantidadIngresada { get; set; }
        public string Descripcion { get; set; }
        public virtual Inventario Inventario { get; set; }
    }
}