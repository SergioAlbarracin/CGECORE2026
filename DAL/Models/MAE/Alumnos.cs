using DAL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class Cursos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public virtual Unidades Unidad { get; set; }
        public virtual Niveles Nivel { get; set; }
        public virtual Personas UsuarioBaja  { get; set; }
        public DateTime? FechaBaja { get; set; }

    }

    public class Niveles
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public virtual Personas UsuarioBaja { get; set; }
        public DateTime? FechaBaja { get; set; }
    }
    
    public class CondicionesIVA
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
 
    public class Alumnos
    {
        public int Id { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public int DNI { get; set; }
        public string eMail { get; set; }
        public string Telefono { get; set; }
        public string Domicilio { get; set; }
        public string Localidad { get; set; }
        public string CodigoPostal { get; set; }
        public virtual Provincias Provincia { get; set; }
        public virtual Personas UsuarioBaja { get; set; }
        public DateTime? FechaBaja { get; set; }

    }
    public class AlumnosCursos
    {
        public int Id { get; set; }
        public virtual Alumnos Alumno { get; set; }
        public virtual Cursos Curso { get; set; }
        public DateTime? Inicio { get; set; }
        public DateTime? Final { get; set; }
        public virtual Personas UsuarioBaja { get; set; }
        public DateTime? FechaBaja { get; set; }
    }
    public class AlumnosResponsable
    {
        public int Id { get; set; }
        public virtual Alumnos Alumno { get; set; }
        public virtual Personas Responsable { get; set; }
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public virtual Personas UsuarioBaja { get; set; }
        public DateTime? FechaBaja { get; set; }
    }   
    public class ConceptosMAE
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public virtual Unidades Unidad { get; set; }
        public virtual Personas UsuarioBaja { get; set; }
        public DateTime? FechaBaja { get; set; }
    }
    public class CuotasMAE
    {
        public int Id { get; set; }
        public virtual ConceptosMAE Concepto { get; set; }
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public decimal Importe { get; set; }
        public virtual Personas UsuarioBaja { get; set; }
        public DateTime? FechaBaja { get; set; }
    }
    public class Facturas
    {
        public int Id { get; set; }
        public virtual Personas UsuarioBaja { get; set; }
        public DateTime? FechaBaja { get; set; }
        public virtual Alumnos Alumno { get; set; }
    }
}
