using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Commons;
using System.Data;

namespace DAL.Models
{
    public class EscalasCabecera
    {
        public int Id { get; set; }
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public virtual List<EscalasRenglones> Renglones { get; set; }
        public double ValorReferenciaViatico {get;set;}
        public decimal Valor88DocenteCargo1 { get; set; }
        public decimal Valor88DocenteCargo2 { get; set; }
        public float Valor88Hora { get; set; }
        public decimal ValorSMVM { get; set; }
        public decimal ValorSMVMGanancias { get; set; }
        public decimal ValorControlConceptos { get; set; }
        public string Observaciones { get; set; }
        public DateTime? FechaBaja { get; set; }
    }
    public class EscalasDGSCabecera
    {
        public int Id { get; set; }
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public virtual List<EscalasDGSRenglones> Renglones { get; set; }
        public string Observaciones { get; set; }
        public DateTime? FechaBaja { get; set; }
    }
    public class EscalasRenglones
    {
        public int Id { get; set; }
        public virtual EscalasCabecera Cabecera { get; set; }
        public virtual Categorias Categoria { get; set; }
        public double Haber { get; set; }
        public double PorcentajeHaberReferencia { get; set; }
        public double ValorElecciones { get; set; }
        public decimal HaberReferencia { get; set; }
        public decimal Poliza932 { get; set; }
        public decimal Poliza935 { get; set; }
        public decimal Poliza9352 { get; set; }
        public decimal TramoIntermedio { get; set; }
        public decimal TramoAvanzado { get; set; }
        public decimal AsignacionGrado { get; set; }
    }
    public class EscalasDGSRenglones
    {
        public int Id { get; set; }
        public virtual EscalasDGSCabecera Cabecera { get; set; }
        public virtual Unidades Unidad { get; set; }
        public decimal Menor { get; set; }
        public decimal Mayor { get; set; }
        public decimal ConAsistencia { get; set; }
    }
    public class EscalasConceptos
    {
        public int Id { get; set; }
        public virtual EscalasCabecera Cabecera { get; set; }
        public virtual Categorias Categoria { get; set; }
        public virtual ConceptosHaberes Concepto { get; set; }
        public decimal Importe { get; set; }
        public decimal Porcentaje { get; set; }
        public decimal ImporteHoras { get; set; }
    }

    public class EscalasSeguros
    {
        public int Id { get; set; }
        public virtual EscalasCabecera Cabecera { get; set; }
        public virtual Categorias Categoria { get; set; }
        public virtual ConceptosHaberes Concepto { get; set; }
        public int EdadDesde { get; set; }
        public int EdadHasta { get; set; }
        public decimal Importe { get; set; }
    }

    public class EscalasDestinos
    {
        public int Id { get; set; }
        public virtual Destinos Destino { get; set; }
        public virtual EscalasCabecera Cabecera { get; set; }
        public virtual NivelesJerarquicosExterior NivelJerarquico { get; set; }
        public double ValorExterior { get; set; }
    }

    public class NivelesJerarquicosExterior
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }

    public class EscalasAntiguedadDocentes
    {
        public int Id { get; set; }
        public int Desde { get; set; }
        public int Hasta { get; set; }
        public decimal Coeficiente { get; set; }
    }
    public class EscalasCabeceraDTO
    {
        public int Id { get; set; }
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public string Observaciones { get; set; }
    }
    public class EscalasRenglonesDTO
    {
        public int Id { get; set; }
        public int Codigo { get; set; }
        public string Categoria { get; set; }
        public double Haber { get; set; }
    }
    public class EscalasDGSRenglonesDTO
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Unidad { get; set; }
        public decimal Menor { get; set; }
        public decimal Mayor { get; set; }
        public decimal ConAsistencia { get; set; }
    }
    public class EscalasConceptosDTO
    {
        public int Id { get; set; }
        public int CodigoCategoria { get; set; }
        public string Categoria { get; set; }
        public int Codigo { get; set; }
        public string SubCodigo { get; set; }
        public string Nombre { get; set; }
        public double Importe { get; set; }
        public double ImporteHora { get; set; }
    }
}
