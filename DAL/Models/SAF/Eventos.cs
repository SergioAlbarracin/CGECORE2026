using DAL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class EventosCalendario
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; }
        public virtual ColoresEventosCalendario Color { get; set; }
        public virtual Modulos Modulo { get; set; }
        public bool EventoSoloCGE { get; set; }
    }
    public class ColoresEventosCalendario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string ColorBack { get; set; }
        public string ColorFont { get; set; }

    }
    public class EventosCalendarioDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; }
        public string Color { get; set; }
    }
}
