using DAL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class TiposEfectos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class GruposComodidad
    {
        public int Id { get; set; }
        public virtual TiposEfectos TipoEfecto {get; set; }
        public string Nombre { get; set; }
    }
    public class ClasificadorGastos
    {
        public int Id { get; set; }
        public int Inciso { get; set; }
        public int PartidaPrincipal { get; set; }
        public int PartidaParcial { get; set; }
        public string Nombre { get; set; }
    }
    public class UnidadesMedida
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class Efectos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public virtual TiposEfectos TipoEfecto { get; set; }
        public virtual GruposComodidad GrupoComodidad { get; set; }
        public virtual ClasificadorGastos Imputacion { get; set; }
        public string Descripcion { get; set; }
        public virtual UnidadesMedida UnidadMedida { get; set; }
        public virtual CatalogoArgentinaCompra ArgentinaCompra { get; set; }
        public DateTime? FechaBaja { get; set; }
        public string Token { get; set; }
        public byte[] QR { get; set; }
        public byte[] Imagen { get; set; }
        public string ObtenerImageSrc()
        {
            return ImagesService.ObtenerImgSrc(Imagen);
        }
        public string ObtenerQRSrc()
        {
            return ImagesService.ObtenerImgSrc(QR);
        }
    }
    public class EfectosDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string GrupoComodidad { get; set; }
        public string UnidadMedida { get; set; }
        public string Tipo { get; set; }
    }
    public class Propiedades
    { 
        public int Id { get; set; }
        public string Nombre { get; set; }
}
    public class EfectosPropiedades
    {
        public int Id { get; set; }
        public virtual Efectos Efecto { get; set; }
        public virtual Propiedades Propiedad { get; set; }
        public string Valor { get; set; }

    }
    public class EfectosPropiedadesDTO
    {
        public int Id { get; set; }
        public string Propiedad { get; set; }
        public string Valor { get; set; }

    }

    public class CatalogoArgentinaCompra
    {
        public int Id { get; set; }
        public int Clase { get; set; }
        public int Item { get; set; }
        public int IPP { get; set; }
        public string Descripcion { get; set; }
    }
}
