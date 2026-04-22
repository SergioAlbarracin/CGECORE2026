using DAL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class Monedas
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }

        public virtual Personas UsuarioBaja  { get; set; }
        public DateTime? FechaBaja { get; set; }

    }

    public class UbicacionesGeograficas
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public virtual Personas UsuarioBaja { get; set; }
        public DateTime? FechaBaja { get; set; }
    }
 
    public class Actividades
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public virtual SubProgramas SubProgramas { get; set; }

    }
    public class Obras
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public virtual Proyectos Proyectos { get; set; }
    }
    public class Proyectos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public DateTime? FechaBaja { get; set; }
    }
    public class ActividadesInternas
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public virtual SAF SAF { get; set; }
        public virtual Unidades Unidad { get; set; }
        public DateTime? FechaBaja { get; set; }

    }
    public class Anexos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class Tareas
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
    }

    public class EstructurasProgramaticas
    {
        public int Id { get; set; }
        public virtual FuentesFinanciamiento FuenteFinanciamiento { get;  set; }
        public virtual Ejercicios Ejercicio { get; set; }
        public virtual Actividades Actividades { get; set; }
        public virtual ActividadesInternas ActividaInterna { get; set; } 
        public virtual Obras Obra { get; set; }
        public virtual Monedas Moneda { get; set; }
        public virtual SubProgramas SubPrograma { get; set; }
        public virtual UbicacionesGeograficas UbicacionGeografica { get; set; }
        public virtual Tareas Tareas { get; set; }
        public DateTime? FechaBaja { get; set; }
        public virtual Personas UsuarioBaja { get; set; }
        public virtual Anexos Anexo { get; set; }

    }

    public class EstructurasProgramaticasDTO
    {
        public int Id { get; set; }
        public string FF { get; set; }
        public string Programa { get; set; }
        public string SubPrograma { get; set; }
        public string Actividad { get; set; }
        public string Proyecto { get; set; }
        public string Obra { get; set; }
        public string ActividadInterna { get; set; }
        public string UbicacionGeografica { get; set; }
        public string Moneda { get; set; }
        public string Ejercicio { get; set; }
        public string Tarea { get; set; }
        public string Anexo { get; set; }

    }
}
