using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Mensaje
    {
        public Int64 Men_id { get; set; }
        public string Per_Apellido { get; set; }
        public string Per_Nombres { get; set; }
        public DateTime Men_Fecha_Hora { get; set; }
        public string Men_Texto { get; set; }
        public Boolean sentido_mensaje { get; set; }
    }
    public class Crea_Mensaje
    {
        public int Per_id { get; set; }
        public string Men_Texto { get; set; }
        public string Mut_uat { get; set; }
        public int status { get; set; }
        public string mensaje { get; set; }
    }
    public class Historial_Usuarios_Mensajes
    {
        public Int64 Per_id { get; set; }
        public DateTime Men_Fecha_Hora { get; set; }
        public string Per_foto { get; set; }
        public string Men_Resumen { get; set; }
        public string Per_Apellido { get; set; }
        public string Per_Nombres { get; set; }
    }
    public class Borra_Mensaje
    {
        public Int64 Per_id { get; set; }
        public int Men_id { get; set; }
        public string Mut_uat { get; set; }
        public int status { get; set; }
        public string mensaje { get; set; }
    }

    public class Lista_Personas
    {
        public int per_id { get; set; }
        public string Per_Apellido { get; set; }
        public string Per_Nombres { get; set; }
        public string Per_Foto { get; set; }
    }

}
