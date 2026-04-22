using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Commons;
using System.Data;

namespace DAL.Models
{
        
    public class Haberes
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
        public string EstadoPago { get; set; }
        public int EstadoPagoId { get; set; }
        public string EstadoCertificado { get; set; }
        public string TokenOfPersonal { get; set; }
        public string TokenULH { get; set; }
        public int EstadoCertificadoId { get; set; }
        public int Tipo { get; set; }
    }
    public class PersonalLiquidadoDTO
    {
        public Int64 Id { get; set; }
        public string Categoria { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public int EstadoId { get; set; }
        public string Estado { get; set; }
        public string Unidad { get; set; }
        public string Motivo { get; set; }
    }
    public class PersonalDependenciasDTO
    {
        public Int64 Id { get; set; }
        public string Categoria { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Dependencia { get; set; }
        public string DNI { get; set; }
        public string Unidad { get; set; }
    }

    public class ReciboHaberes
    {
        public string ReciboPDF { get; set; }
    }
    public class CalculoAnexosDPTO
    {
        public bool Anexo1 { get; set; }
        public string NombreAnexo1 { get; set; }
        public bool Anexo2 { get; set; }
        public string NombreAnexo2 { get; set; }
        public bool Anexo3 { get; set; }
        public string NombreAnexo3 { get; set; }
        public bool Anexo4 { get; set; }
        public string NombreAnexo4 { get; set; }
        public bool Anexo5 { get; set; }
        public string NombreAnexo5 { get; set; }
        public bool Anexo6 { get; set; }
        public string NombreAnexo6 { get; set; }
        public bool Anexo7 { get; set; }
        public string NombreAnexo7 { get; set; }
        public bool Anexo8 { get; set; }
        public string NombreAnexo8 { get; set; }
        public bool Anexo9 { get; set; }
        public string NombreAnexo9 { get; set; }
        public bool Anexo10 { get; set; }
        public string NombreAnexo10 { get; set; }
        public bool Anexo11 { get; set; }
        public string NombreAnexo11 { get; set; }
        public bool Anexo12 { get; set; }
        public string NombreAnexo12 { get; set; }
        public bool Anexo13 { get; set; }
        public string NombreAnexo13 { get; set; }
        public bool Anexo14 { get; set; }
        public string NombreAnexo14 { get; set; }
        public bool Anexo15 { get; set; }
        public string NombreAnexo15 { get; set; }
        public bool Anexo16 { get; set; }
        public string NombreAnexo16 { get; set; }
        public bool Anexo17 { get; set; }
        public string NombreAnexo17 { get; set; }
        public bool Anexo18 { get; set; }
        public string NombreAnexo18 { get; set; }
        public bool Anexo19 { get; set; }
        public string NombreAnexo19 { get; set; }
        public bool Anexo20 { get; set; }
        public string NombreAnexo20 { get; set; }
        public bool Anexo21 { get; set; }
        public string NombreAnexo21 { get; set; }
        public bool Anexo22 { get; set; }
        public string NombreAnexo22 { get; set; }
        public bool Anexo23 { get; set; }
        public string NombreAnexo23 { get; set; }
        public bool Anexo45 { get; set; }
        public string NombreAnexo45 { get; set; }
        public int LiquidacionId { get; set; }
    }
    public class CalculoArchivosOrganismos
    {
        public bool Archivo1 { get; set; }
        public string NombreArchivo1 { get; set; }
        public bool Archivo2 { get; set; }
        public string NombreArchivo2 { get; set; }
        public bool Archivo3 { get; set; }
        public string NombreArchivo3 { get; set; }
        public bool Archivo4 { get; set; }
        public string NombreArchivo4 { get; set; }
        public bool Archivo5 { get; set; }
        public string NombreArchivo5 { get; set; }
        public bool Archivo6 { get; set; }
        public string NombreArchivo6 { get; set; }
        public bool Archivo7 { get; set; }
        public string NombreArchivo7 { get; set; }
        public bool Archivo8 { get; set; }
        public string NombreArchivo8 { get; set; }
        public bool Archivo9 { get; set; }
        public string NombreArchivo9 { get; set; }
        public bool Archivo10 { get; set; }
        public string NombreArchivo10 { get; set; }
        public bool Archivo11 { get; set; }
        public string NombreArchivo11 { get; set; }
        public bool Archivo12 { get; set; }
        public string NombreArchivo12 { get; set; }
        public bool Archivo13 { get; set; }
        public string NombreArchivo13 { get; set; }
        public bool Archivo14 { get; set; }
        public string NombreArchivo14 { get; set; }
        public bool Archivo15 { get; set; }
        public string NombreArchivo15 { get; set; }
        public bool Archivo16 { get; set; }
        public string NombreArchivo16 { get; set; }
        public bool Archivo17 { get; set; }
        public string NombreArchivo17 { get; set; }
        public bool Archivo18 { get; set; }
        public string NombreArchivo18 { get; set; }
        public bool Archivo19 { get; set; }
        public string NombreArchivo19 { get; set; }
        public bool Archivo23 { get; set; }
        public string NombreArchivo23 { get; set; }
        public bool Archivo29 { get; set; }
        public string NombreArchivo29 { get; set; }
        public bool Archivo30 { get; set; }
        public string NombreArchivo30 { get; set; }
        public bool Archivo33 { get; set; }
        public string NombreArchivo33 { get; set; }
        public int LiquidacionId { get; set; }
        public bool Archivo36 { get; set; }
        public string NombreArchivo36 { get; set; }
        public bool Archivo37 { get; set; }
        public string NombreArchivo37 { get; set; }
        public bool Archivo38 { get; set; }
        public string NombreArchivo38 { get; set; }
        public bool Archivo41 { get; set; }
        public string NombreArchivo41 { get; set; }
        public bool Archivo44 { get; set; }
        public string NombreArchivo44 { get; set; }
        public bool Archivo45 { get; set; }
        public string NombreArchivo45 { get; set; }
        public bool Archivo46 { get; set; }
        public string NombreArchivo46 { get; set; }
        public bool Archivo47 { get; set; }
        public string NombreArchivo47 { get; set; }
    }
}                                                                                                                                                         