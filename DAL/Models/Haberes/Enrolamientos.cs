using DAL.Services;
using System;

namespace DAL.Models
{
    public class Enrolamientos
    {
        public Int64 Id { get; set; }
        public virtual Personas Persona { get; set; }
        public DateTime FechaHora { get; set; }
        public virtual TiposEnrolamientos Tipo { get; set; }
        public string Observaciones { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string FullName { get; set; }
        public string TipoNombre { get; set; }
        public string EstadoEnrolamiento { get; set; }
        public Int32 TipoId { get; set; }
        public Int32 DNI { get; set; }
        public Int64 PersonaId { get; set; }
        public byte[] Foto { get; set; }
        public string ObtenerImageSrc()
        {
            return ImagesService.ObtenerImgSrc(Foto);
        }
    }

    public class TiposEnrolamientos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
}