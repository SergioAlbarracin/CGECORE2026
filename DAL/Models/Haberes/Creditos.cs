using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Commons;
using System.Data;
using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
        
    public class Creditos
    {
        public int Id { get; set; }
        public Int64 Numero { get; set; }
        public string Entidad { get; set; }
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public string Estado { get; set; }
        public double Descontado { get; set; }
        public int Cuotas { get; set; }
        public double ValorCuota { get; set; }
    }

    public class DatosPrestamo
    {
        public int EntidadId { get; set; }
        public Int64 Numero { get; set; }
        public int LegajoId { get; set; }
    }
    public class CuentaCorriente
    {
        public int NumeroCuota { get; set; }
        public DateTime Fecha { get; set; }
        public string TipoMovimiento { get; set; }
        public decimal Debito { get; set; }
        public decimal Credito { get; set; }
        public decimal Saldo { get; set; }
        public decimal Capital { get; set; }
        public decimal SaldoCapital { get; set; }
    }

    public class SolicitaPrestamo
    {
        public int Id { get; set; }
        public int LineaPrestamoId { get; set; }

        [Display(Name = "Importe a Solicitar")]
        [DisplayFormat(DataFormatString = "{0:n0}")] 
        public decimal ImporteSolicitado { get; set; }
        public Int64 DniCodeudor { get; set; }

        [Display(Name = "Haber Considerado")]
        [DisplayFormat(DataFormatString = "{0:n0}")]
        public decimal HaberTabla { get; set; }
        public float PIC { get; set; }
        public int CantidadCuotas { get; set; }
        public virtual List<PrestamoRenglones> Renglones { get; set; }
        public bool AceptaJuridico { get; set; }
        public string TextoJuridico { get; set; }
        public int status { get; set; }
        public string mensaje { get; set; }
    }

    public class ValoresLegajo
    {
        public decimal PorcentajeHaberes { get; set; }
        public decimal HaberTabla { get; set; }
        public decimal HaberSeleccionado { get; set; }
        public decimal CuotaMaxima { get; set; }
        public decimal TopeCredito { get; set; }
        public decimal ImportePrestamo { get; set; }
        public int CantidadCuotasLinea { get; set; }
        public double InteresDiario { get; set; }
        public decimal HaberBruto { get; set; }
        public decimal HaberNeto { get; set; }
        public int LineaPrestamoId { get; set; }
        public int status { get; set; }
        public float Pic { get; set; }
        public double cft { get; set; }
        public string mensaje { get; set; }

    }
    public class PrestamoRenglones
    {
        public int Id { get; set; }
        public int CantidadCuotas { get; set; }
        public decimal ValorCuota { get; set; }
        public decimal PICCuota { get; set; }
        public decimal PIC { get; set; }
    }
    public class LineasPrestamos
    {
        public int Id { get; set; }
        public string Abreviatura { get; set; }
        public string Nombre { get; set; }
    }
}
