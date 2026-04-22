using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class UAT
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public string Token { get; set; }
        public string TokenPersona { get; set; }
        public DateTime FechaHora { get; set; }
        public string IPAddress { get; set; }
    }
}
