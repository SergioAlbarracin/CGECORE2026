using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Commons;
using System.Data;

namespace DAL.Models
{
    public class MotivosConsultas
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class Consultas
    {
        public int Id { get; set; }
        public string Motivo { get; set; }
        public int MotivoId { get; set; }
        public int LegajoId { get; set; }
        public int UsuarioId { get; set; }
        public string Usuario { get; set; }
        public string Texto { get; set; }
        public DateTime FechaHora { get; set; }
        public string RespuestaFechaHora { get; set; }
        public string TextoRespuesta { get; set; }
        public string Estado { get; set; }
        public int EstadoId { get; set; }
    }

    public class ConsultasBinarios
    {
        public int ConsultaId { get; set; }
        public string Descripcion { get; set; }
        public byte[] Binario { get; set; }
    }
    public class Novedades
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Texto { get; set; }
        public DateTime FechaHora { get; set; }
        public byte[] Imagen { get; set; }
        public virtual Colores Color { get; set; }
    }
}
