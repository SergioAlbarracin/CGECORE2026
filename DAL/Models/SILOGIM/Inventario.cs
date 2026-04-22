using System;

namespace DAL.Models
{

    public class TiposMovimientoInventario
    {
        public int Id { get;set; }
        public string Nombre { get; set; }
    }
    public class Inventario
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public virtual Efectos Efecto { get; set; }
        public virtual DepositosSectores DepositoSector { get; set; }
        public decimal Cantidad { get; set; }
        public virtual TiposMovimientoInventario TipoMovimiento { get; set; }
        public string Observaciones { get; set; }
          
    }
}
