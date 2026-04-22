using System;
namespace DAL.Models
{
    public class Juicios
    {
        public Int64 Id { get; set; }
        public string Fecha { get; set; }
        public string Autos { get; set; }
        public string Expediente { get; set; }
        public string Abogado { get; set; }
        public string Jurisdiccion { get; set; }
        public string Juzgado { get; set; }
        public string EstadoActual { get; set; }
    }

    public class Eventos
    {
        public Int64 Id { get; set; }
        public string TipoEvento { get; set; }
        public string Fecha { get; set; }
        public string Observaciones { get; set; }
        public Decimal Importe { get; set; }
    }
}