using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Commons;
using System.Data;

namespace DAL.Models
{
    public class RubrosPreguntas
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class PreguntasFrecuentes
    {
        public int Id { get; set; }
        public virtual RubrosPreguntas Rubro { get; set; }
        public string Pregunta { get; set; }
        public string Respuesta { get; set; }
        public DateTime FechaHora { get; set; }
        public int Orden { get; set; }
        public byte[] Binario { get; set; }
    }
    public class PreguntasFrecuentesDTO
    {
        public int Id { get; set; }
        public string Rubro { get; set; }
        public string Pregunta { get; set; }
        public string Respuesta { get; set; }
        public DateTime FechaHora { get; set; }
        public int EsAdministrador { get; set; }
        public int Orden { get; set; }
        public bool ConBinario { get; set; }
    }
}
