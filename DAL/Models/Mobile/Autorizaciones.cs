using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Tipos_Autorizaciones
    {
        public Int64 Tia_id { get; set; }
        public string Tia_Nombre { get; set; }
    }
    public class MAutorizaciones
    {
        public Int64 Aut_id { get; set; }
        public int Tia_id { get; set; }
        public string Aut_Apellido { get; set; }
        public string Aut_Nombres { get; set; }
        public string Aut_DNI { get; set; }
        public DateTime Aut_Desde { get; set; }
        public DateTime Aut_Hasta { get; set; }
        public int Aut_Estado { get; set; }
    }
    public class Model_Graba_Autorizacion
    {
        public string Mut_uat { get; set; }
        public string Tia_id { get; set; }
        public string Aut_Apellido { get; set; }
        public string Aut_Nombres { get; set; }
        public string Aut_Dni { get; set; }
        public DateTime Aut_Desde { get; set; }
        public DateTime Aut_Hasta { get; set; }
        public int Aut_Estado { get; set; }
        public int Lot_id { get; set; }
        public int status { get; set; }
        public string mensaje { get; set; }
    }
    public class Borra_Autorizacion
    {
        public Int64 Aut_id { get; set; }
        public string Mut_uat { get; set; }
        public int status { get; set; }
        public string mensaje { get; set; }
    }

}
