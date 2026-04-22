using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class TraeUsuario
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public Int32 DNI { get; set; }
        public string Password { get; set; }
        public int status { get; set; }
        public string mensaje { get; set; }
    }
}
