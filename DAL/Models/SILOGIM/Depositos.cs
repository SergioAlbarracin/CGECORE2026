using DAL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class TiposDepositos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class Depositos
    {
        public int Id { get; set; }
        public virtual TiposDepositos TipoDeposito {get; set; }
        public string Nombre { get; set; }
        public virtual Unidades Unidad { get; set; }
        public DateTime? FechaBaja { get; set; }
    }
    public class DepositosDTO
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public string Nombre { get; set; }
    }

    public class DepositosSectores
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public virtual Depositos Deposito { get; set; }
    }
}