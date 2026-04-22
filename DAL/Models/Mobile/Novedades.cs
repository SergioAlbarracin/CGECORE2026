using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class MNovedades
    {
        public Int64 Nov_id { get; set; }
        public string Nov_titulo { get; set; }
        public DateTime Nov_Fecha { get; set; }
        public string Nov_Texto { get; set; }
        public string Nov_Imagen { get; set; }
        public string Nov_Color { get; set; }
    }
}
