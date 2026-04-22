using DAL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{

    public class ServiciosBasicos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class Medidores
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public virtual Unidades Unidad { get; set; }
        public virtual ServiciosBasicos TipoServicioBasico { get; set; }
        public string UnidadMedidaConsumo { get; set; }
        public int DiasFrecuenciaFacturacion { get; set; }
        public DateTime? FechaBaja { get; set; }
    }

    public class ComprobantesServiciosBasicos
    {
        public int Id { get; set; }
        public virtual Medidores Medidor { get; set; }
        public decimal Consumo { get; set; }
        public decimal ImporteFactura { get; set; }
        public string NumeroFactura { get; set; }
        public string Periodo { get; set; }
        public DateTime FechaComprobante { get; set; }
        public DateTime FechaRecepcion { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public DateTime? FechaRecepcionSAF { get; set; }
        public DateTime? FechaCompromiso { get; set; }
        public DateTime? FechaOrdenPago { get; set; }
        public DateTime? FechaPagado { get; set; }
        public string NumeroComprobanteESIDIF { get; set; }
        public string EjercicioComprobanteESIDIF { get; set; }
        public virtual TiposComprobantesESIDIF TipoComprobanteESIDIF { get; set; }
        public virtual Personas IngresaComprobante { get; set; }
        public virtual Personas RecepcionSAF { get; set; }
        public byte[] Binario { get; set; }
        public byte[] QR { get; set; }
        public string Token { get; set; }
        public string Observaciones { get; set; }
        public DateTime? RechazoSAF { get; set; }
        public virtual Personas RechazadoPor { get; set; }
        public string ObservacionesRechazo { get; set; }
        public DateTime? Anulacion { get; set; }
        public virtual Personas UsuarioAnulador { get; set; }
        public string Estado()
        {
            if (QR==null)
            {
                return "Ingresada";
            }
            else if (FechaRecepcionSAF == null && RechazoSAF == null)
            {
                return "Proceso Firma";
            }
            else if (RechazoSAF != null)
            {
                return "Rechazada: " + ObservacionesRechazo;
            }
            else if (FechaRecepcionSAF != null && FechaCompromiso == null)
            {
                return "Recepcion SAF: " + Convert.ToDateTime(FechaRecepcionSAF).ToString("dd/MM/yyy");
            }
            else if (FechaCompromiso != null && FechaOrdenPago == null)
            {
                return "Comprometida: " + Convert.ToDateTime(FechaCompromiso).ToString("dd/MM/yyy");
            }
            else if (FechaOrdenPago != null && FechaPagado == null)
            {
                return "Devengada: " + Convert.ToDateTime(FechaCompromiso).ToString("dd/MM/yyy");
            }
            else if (FechaPagado != null)
            {
                return "Pagada: " + Convert.ToDateTime(FechaPagado).ToString("dd/MM/yyy");
            }
            else
            {
                return "Sin Determinar";
            }
        }
        public int EstadoId()
        {
            if (QR == null)
            {
                return 0;
            }
            else if (FechaRecepcionSAF == null && RechazoSAF == null)
            {
                return 1;
            }
            else if (RechazoSAF != null)
            {
                return 2;
            }
            else if (FechaRecepcionSAF != null && FechaCompromiso == null)
            {
                return 3;
            }
            else if (FechaCompromiso != null && FechaOrdenPago == null)
            {
                return 4;
            }
            else if (FechaOrdenPago != null && FechaPagado == null)
            {
                return 5;
            }
            else if (FechaPagado != null)
            {
                return 6;
            }
            else
            {
                return 0;
            }
        }
    }
    public class MedidoresDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string TipoServicioBasico { get; set; }
    }
    public class ComprobantesServiciosBasicosDTO
    {
        public int Id { get; set; }
        public string Medidor { get; set; }
        public decimal Importe { get; set; }
        public string Observaciones { get; set; }
        public string Periodo { get; set; }
        public string Estado { get; set; }
        public int EstadoId { get; set; }
        public string Fecha { get; set; }
        public string FechaVencimiento { get; set; }
        public string FechaSAF { get; set; }
        public string FechaCompromiso { get; set; }
        public string FechaDevengado { get; set; }
        public string FechaPago { get; set; }
        public string NumeroFactura { get; set; }
    }
    public class TiposComprobantesESIDIF
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
}
