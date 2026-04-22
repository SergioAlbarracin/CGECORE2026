using DAL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class EstadosSolicitudesPresupuestarias
    {
        public int Id { get; set; }
        public string Nombre { get; set; }


    }
    public class TiposSolicitudesPresupuestarias
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

    }
    public class SolicitudesPresupuestarias
    {
        public int Id { get; set; }
        public virtual SAF SAF { get; set; }
        public DateTime FechaHora { get; set; }
        public string Descripcion { get; set; }
        public virtual Personas UsuarioSAF { get; set; }
        public virtual TiposSolicitudesPresupuestarias Tipo { get; set; }
        public string Token { get; set; }
        public byte[] QR { get; set; }
        public byte[] DocumentacionRespaldatoria { get; set; }
        public virtual Personas AprobadoPor { get; set; }
        public DateTime? ApobadoFecha { get; set; }
        public virtual EstadosSolicitudesPresupuestarias Estado { get; set; }
        public virtual Personas RechazadoPor { get; set; }
        public DateTime? RechazadoFecha { get; set; }
        public string MotivoRechazo { get; set; }
        public virtual Ejercicios Ejercicio { get; set; }
        public DateTime? FechaBaja { get; set; }
        public virtual Personas UsuarioBaja { get; set; }
        public virtual Personas EnviadoPor {get;set;}
        public DateTime? FechaHoraEnviadoCGE { get; set; }
    }

    public class SolicitudesPresupuestariasDTO
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public string  Estado { get; set; }
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; }
        public bool ConDocumentacion { get; set; }
        public string Unidad { get; set; }
    }


    public class SolicitudesPresupuestariasRenglones
    {
        public int Id { get; set; }
        public virtual SolicitudesPresupuestarias Cabecera { get; set; }
        public virtual EstructurasProgramaticas Estructura { get; set; }
        public virtual ClasificadorGastos IPP { get; set; }
        public decimal Credito { get; set; }
        public decimal Compromiso { get; set; }
        public decimal DevengadoMes1 { get; set; }
        public decimal DevengadoMes2 { get; set; }
        public decimal DevengadoMes3 { get; set; }
        public string Descripcion { get; set; }
    }

    public class SolicitudesPresupuestariasRenglonesDTO
    {
        public int Id { get; set; }
        public string FF { get; set; }
        public string Actividad { get; set; }
        public string ActividadInterna { get; set; }
        public string Tarea { get; set; }
        public string Proyecto { get; set; }
        public string Obra { get; set; }
        public string Moneda { get; set; }
        public string Programa { get; set; }
        public string SubPrograma { get; set; }
        public string UbicacionGeografica { get; set; }
        public string Inciso { get; set; }
        public string PartidaPrincipal { get; set; }
        public string PartidaParcial { get; set; }
        public decimal Credito { get; set; }
        public decimal Compromiso { get; set; }
        public decimal DevengadoMes1 { get; set; }
        public decimal DevengadoMes2 { get; set; }
        public decimal DevengadoMes3 { get; set; }
    }
}
