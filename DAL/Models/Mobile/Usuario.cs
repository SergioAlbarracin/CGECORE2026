using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Datos_Usuario
    {
        public int Usu_id { get; set; }
        public string Usu_Apellido { get; set; }
        public string Usu_Nombre { get; set; }
        public Int64 usu_DNI { get; set; }
        public string uni_Abrev { get; set; }
        public string Usu_Mail { get; set; }
        public string Usu_Telefono { get; set; }
        public string Usu_Celular { get; set; }
        public string Usu_Foto { get; set; }
        public string Usu_Password { get; set; }
        public bool Usu_Notificaciones { get; set; }
        public bool Usu_Muestra_Foto { get; set; }
        public bool Usu_Visible { get; set; }
    }
    public class Actuliza_Datos_Usuario
    {
        public string Mut_UAT { get; set; }
        public int status { get; set; }
        public string mensaje { get; set; }
        public string Usu_Mail { get; set; }
        public string Usu_Telefono { get; set; }
        public string Usu_Celular { get; set; }
        public string Usu_Foto { get; set; }
        public bool Usu_Notificaciones { get; set; }
        public bool Usu_Muestra_Foto { get; set; }
        public bool Usu_Visible { get; set; }
    }
}
