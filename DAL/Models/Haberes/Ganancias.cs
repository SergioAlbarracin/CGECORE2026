using DAL.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Xml.Serialization;

namespace DAL.Models
{

    public class PresentacionesGanancias
    {
        public int Id { get; set; }
        public int Ejercicio { get; set; }
        public int NumeroPresentacion { get; set; }
        public DateTime FechaPresentacion { get; set; }
        public DateTime FechaSubida { get; set; }
        public virtual Personas Persona { get; set; }
        public byte[] PDF { get; set; }
        public string AgenteRetencionCUIT { get; set; }
        public string AgenteRetencionDenominacion { get; set; }
        public int MesesPatagonica { get; set; }
    }
    public class ConceptosDeducciones
    {
        public int Id { get; set; }
        public int CodigoAFIP { get; set; }
        public string Nombre { get; set; }
        public bool Habilitado { get; set; }
        public decimal TopeImporte { get; set; }
        public decimal TopePorcentajeGananciaNoImponible { get; set; }
        public decimal TopePorcentajeGananciaNoImponibleSinAportes { get; set; }
        public decimal TopePorcentajeGananciaNetaAcumulada { get; set; }
    }
    public class PresentacionesGananciasDeducciones
    {
        public int Id { get; set; }
        public virtual PresentacionesGanancias Cabecera { get; set; }
        public virtual ConceptosDeducciones Concepto { get; set; }
        public string NumeroDocumento { get; set; }
        public string Denominacion { get; set; }
        public string Descripcion { get; set; }
        public int MesInicio { get; set; }
        public int MesFinal { get; set; }
        public decimal Importe { get; set; }
    }
    public class ParentescosAFIP
    {
        public int Id { get; set; }
        public int CodigoAFIP { get; set; }
        public string Nombre { get; set; }
    }
    public class TiposDocumentoAFIP
    {
        public int Id { get; set; }
        public int CodigoAFIP { get; set; }
        public string Nombre { get; set; }
    }
    public class PresentacionesGananciasFamiliares
    {
        public int Id { get; set; }
        public virtual PresentacionesGanancias Cabecera { get; set; }
        public virtual ParentescosAFIP Parentescos { get; set; }
        public virtual TiposDocumentoAFIP TipoDocumento { get; set; }
        public Int64 NumeroDocumento { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public int MesInicio { get; set; }
        public int MesFinal { get; set; }
        public decimal Porcentaje { get; set; }
        public DateTime? FechaNacimiento { get; set; }
    }
    public class PresentacionesGananciasEmpleadores
    {
        public int Id { get; set; }
        public virtual PresentacionesGanancias Cabecera { get; set; }
        public Int64 CUIT { get; set; }
        public string Denominacion { get; set; }
        public bool AgenteRetencion { get; set; }
        public int Mes { get; set; }
        public decimal ObraSocial { get; set; }
        public decimal SeguridadSocial { get; set; }
        public decimal GananciaBruta { get; set; }
        public decimal Sindicato { get; set; }
        public decimal RetencionesGanancias { get; set; }
        public decimal SAC { get; set; }
        public decimal Ajuste { get; set; }
        public decimal RetribucionesNoHabituales { get; set; }
        public decimal Exento { get; set; }
    }
    public class CertificacionesGanancias
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public virtual LiquidacionesPersonas LiquidacionPersona { get; set; }
        public virtual LiquidacionesMensuales LiquidacionMensual { get; set; }
        public virtual PresentacionesGananciasEmpleadores EmpleadorAgenteRetencion { get; set; }
        public virtual PresentacionesGanancias UltimaPresentacion { get; set; }
        public int LegajoId { get; set; }
        public int LiquidacionId { get; set; }
        public decimal PagoACuentaArt8 { get; set; }
        public decimal ImpuestoRetenidoCedular { get; set; }
        public decimal AlquileresInmuebles10Porciento { get; set; }
        public decimal Haberes { get; set; }
        public decimal Aportes { get; set; }
        public decimal Seguros { get; set; }
        public decimal ObraSocial { get; set; }
        public decimal DeduccionEspecial { get; set; }
        public decimal Pagado { get; set; }
        public decimal Donaciones { get; set; }
        public decimal Reintegrado { get; set; }
        public decimal Intereses { get; set; }
        public decimal OtrasDeducciones { get; set; }
        public decimal MedicinaPrepaga { get; set; }
        public decimal DoceAvaParteDeduccionAdicional { get; set; }
        public decimal ServicioDomestico { get; set; }
        public decimal Viaticos { get; set; }
        public decimal GastosSepelio { get; set; }
        public decimal HonorariosMedicos { get; set; }
        public decimal RemuneracionesOtrosEmpleos { get; set; }
        public decimal ObraSocialOtrosEmpleos { get; set; }
        public decimal AportesOtrosEmpleos { get; set; }
        public decimal ImpuestoDeterminado { get; set; }
        public decimal Subtotal { get; set; }
        public decimal APagar { get; set; }
        public decimal AReintegrar { get; set; }
        public decimal DeduccionEspecifica { get; set; }
        public decimal Esposa { get; set; }
        public decimal GananciaNeta { get; set; }
        public decimal GananciaNetaSobreExcedente { get; set; }
        public decimal GananciaNetaSujetaImpuesto { get; set; }
        public decimal GananciaNoImponible { get; set; }
        public decimal BeneficiosParaLocadores { get; set; }
        public decimal Hijos { get; set; }
        public decimal TotalDeducciones { get; set; }
        public decimal ValorEscala { get; set; }
        public decimal TotalDeduccionesEspeciales { get; set; }
        public int Ejercicio { get; set; }
        public decimal PagoACuenta { get; set; }
        public decimal SAC1 { get; set; }
        public decimal SAC2 { get; set; }
        public decimal RemuneracionComputable { get; set; }
        public decimal ProrrateoSAC { get; set; }
        public decimal SindicatoOtrosEmpleos { get; set; }
        public decimal Alquileres { get; set; }
        public decimal RetencionesOtrosEmpleos { get; set; }
        public decimal Adescontar { get; set; }
        public decimal Sindicato { get; set; }
        public decimal RetribucionesNoHabituales { get; set; }
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public string OtroEmpleadorCUIT { get; set; }
        public string OtroEmpleadorRazonSocial { get; set; }
        public string Descripcion { get; set; }
        public decimal Alicuota { get; set; }
        public decimal ImpuestoRetenido { get; set; }
        public decimal Indumentaria { get; set; }
        public decimal SegurosMixtos { get; set; }
        public decimal SegurosRetiroPrivado { get; set; }
        public decimal GastosEducacion { get; set; }
        public decimal DeduccionIncrementada { get; set; }
        public decimal DeduccionAnexo4 { get; set; }
        public decimal Descontado300Ejercicio { get; set; }
        public decimal AportesAlCapitalSocial { get; set; }
        public decimal Reintegrado5300Ejercicio { get; set; }
        public decimal BrutoAntertico { get; set; }
        public byte[] Binario { get; set; }
        public DateTime? Fechabaja { get; set; }
    }
    public class PresentacionesDTO
    {
        public int Id { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public int NumeroPresentacion { get; set; }
        public DateTime Fecha { get; set; }
        public string Grado { get; set; }
        public string Cuil { get; set; }
        public string Tipo { get; set; }
    }

    public class ValoresGanancias
    {
        public int Id { get; set; }
        public int Desde { get; set; }
        public int Hasta { get; set; }
        public decimal GananciaNoImponible { get; set; }
        public decimal Esposa {get;set;}
        public decimal Hijo {get;set;}
        public decimal HijoIncapacitado { get; set; }
        public decimal OtroFamilia {get;set;}
        public decimal DeduccionEspecial {get;set;}
        public decimal DeduccionEspecifica {get;set;}
        public decimal DeduccionPatagonica {get;set;}
        public decimal EsposaPatagonica {get;set;}
        public decimal HijoPatagonica {get;set;}
        public decimal NoImponiblePatagonica {get;set;}

    }
    public class TopesGanancias
    {
        public int Id { get; set; }
        public int Periodo { get; set; }
        public decimal Seguros { get; set; }
        public decimal Sepelios { get; set; }
        public decimal InteresesHipotecarios { get; set; }
        public decimal PorcentajeIAF { get; set; }
        public decimal Donaciones { get; set; }
        public decimal GastosMedicos { get; set; }
        public decimal PersonalDomestico { get; set; }
        public decimal Alquileres { get; set; }
    }
    public class TablaGanancias
    {
        public int Id { get; set; }
        public int Periodo { get; set; }
        public decimal Desde { get; set; }
        public decimal Hasta { get; set; }
        public decimal Monto { get; set; }
        public decimal Porcentaje { get; set; }
        public decimal Excedente { get; set; }
    }
}
