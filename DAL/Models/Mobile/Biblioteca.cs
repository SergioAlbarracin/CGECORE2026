using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Tipo_Biblioteca
    {
        public Int64 Tib_id { get; set; }
        public string Tib_Nombre { get; set; }
    }
    public class MBiblioteca
    {
            public string Bib_Nombre { get; set; }
            public Int64 Bib_id { get; set; }
    }
}
