using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Commons;
using System.Data;

namespace DAL.Models
{
        
    public class TraeLiquidaciones
    {
        public string UAT { get; set; }
        public string Estado { get; set; }
        public int status { get; set; }
        public string mensaje { get; set; }

        public List<ListaLiquidaciones> Liquidaciones { get; set; }
    }

    public class ListaLiquidaciones
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public int Periodo { get; set; }
    }
    public class TraeCostoUnidad
    {
        public string UAT { get; set; }
        public string Estado { get; set; }
        public int status { get; set; }
        public string mensaje { get; set; }
        public int LiquidacionId { get; set; }
        public List<ListaGrados> CostoGrados { get; set; }
    }

    public class ListaGrados
    {
        public string Abreviatura { get; set; }
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
        public decimal Bruto { get; set; }
        public decimal Contribuciones { get; set; }
        public int CodigoUnidad { get; set; }
    }
}
