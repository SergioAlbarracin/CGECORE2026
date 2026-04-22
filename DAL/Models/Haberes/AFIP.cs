using System;
using System.Collections.Generic;

namespace DAL.Models
{
        
    public class EventosAFIP
    {
        public Int32 Id { get; set; }
        public Int32 Tipo { get; set; }
        public int Ejercicio { get; set; }
        public string Nombre { get; set; }
        public string Detalle { get; set; }
        public DateTime Fecha { get; set; }
        public bool ConBinario { get; set; }
    }
    public class Formulario
    {
        public string FormularioPDF { get; set; }
    }
    public class Ejercicios
    {
        public int Id { get; set; }
        public int Ejercicio { get; set; }
        public string TextoGanancias { get; set; }
        public string LeyendaNotas { get; set; }
    }
    public class MAfipDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<MAfip> Afip { get; set; }
    }
    public class MAfip
    {
        public int Id { get; set; }
        public int Tipo { get; set; }
        public DateTime? FechaHora { get; set; }
        public string Descripcion { get; set; }
    }
    public class MDocumentoAfipDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public int Id { get; set; }
        public int Tipo { get; set; }
        public string Descripcion { get; set; }
        public byte[] Binario { get; set; }
    }
    public class Formulario1357DTO
    {
        public int Id { get; set; }
        public int CantidadCiviles { get; set; }
        public int CantidadMilitares { get; set; }
        public int CantidadDocentes { get; set; }
        public int CantidadPDF { get; set; }
        public Int64 DNI { get; set; }
        public int Ejercicio { get; set; }
        public bool anual { get; set; }
        public int Minutos { get; set; }
        public string Descripcion { get; set; }
    }
}
