using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class MAccesosDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<MAccesos> Accesos { get; set; }
    }
    public class MAccesos
    {
        public Int64 Id { get; set; }
        public DateTime? FechaHora { get; set; }
        public string Puesto { get; set; }
        public string Tipo { get; set; }
    }
    public class MGrabaAccesoDTO
    {
        public string UAT { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public string Token { get; set; }
        public string Coordenadas { get; set; }
    }
    public class Model_Graba_Acceso
    {
        public string Mut_uat { get; set; }
        public string Codigo_QR { get; set; }
        public string Coordenadas { get; set; }
        public int status { get; set; }
        public string mensaje { get; set; }
    }
    public class Borra_Acceso
    {
        public Int64 Acc_id { get; set; }
        public string Mut_uat { get; set; }
        public int status { get; set; }
        public string mensaje { get; set; }
    }
    public class Push
    {
        public string app_id { get; set; }
        public List<string> include_player_ids { get; set; }
        public Idiomas headings { get; set; }
        public Idiomas contents { get; set; }
        public string android_group { get; set; }
    }

    public class Idiomas
    {
        public string en { get; set; }
        public string es { get; set; }
    }


    public class Programas
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Numero { get; set; }
        public DateTime FechaBaja { get; set; }
        public string Codigo { get; set; }
    }
    public class SubProgramas
    {
        public int Id { get; set; }
        public virtual Programas Programa { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
       
    }
   


}
