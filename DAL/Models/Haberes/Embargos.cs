using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Commons;
using System.Data;

namespace DAL.Models
{
        
    public class TiposEmbargos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public virtual ConceptosHaberes Concepto { get; set; }
        public DateTime? FechaBaja { get; set; }
        public bool Bruto { get; set; }
        public bool Neto { get; set; }
        public bool SMVM { get; set; }
        public bool Concepto01 { get; set; }
        public decimal PorcentajeTope { get; set; }
        public bool PermiteMultiples { get; set; }
        public bool NoDescuenta { get; set; }
        public bool Ejecutivo { get; set; }
        public bool NoDescuentaQuiebras { get; set; }
    }
    public class Bancos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string CodigoBCRA { get; set; }
        public DateTime? FechaBaja { get; set; }
    }
    public class PersonasEmbargos
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public virtual TiposEmbargos Tipo { get; set; }
        public string Autos { get; set; }
        public string Juzgado { get; set; }
        public string Juez { get; set; }
        public DateTime? FechaRecepcion { get; set; }
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public decimal ImporteAnterior { get; set; }
        public decimal CuotaFija { get; set; }
        public decimal CuotaFijaSAC { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal PorcentajeBruto { get; set; }
        public decimal PorcentajeSAC { get; set; }
        public decimal PorcentajeSAC2 { get; set; }
        public virtual Bancos Banco { get; set; }
        public string CBU { get; set; }
        public string Expediente { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Domicilio { get; set; }
        public string Telefono { get; set; }
        public string eMail { get; set; }
        public string RazonSocial { get; set; }
        public Int64 CUIT { get; set; }
        public DateTime? FechaBaja { get; set; }
        public int LiquidacionRenglonId { get; set; }
        public decimal UltimoDescuento { get; set; }
        public virtual TipoBancoEmvargo TipoBanco { get; set; }
        public int EmbargoAnteriorId { get; set; }
        public int Cuenta { get; set; }
        public int SubCuenta { get; set; }
        public string NumeroSucursal { get; set; }
        public string NombreSucursal { get; set; }
        public string Observaciones { get; set; }
        public bool Activo { get; set; }
        public decimal Saldo { get; set; }
        public virtual LiquidacionesMensuales LiquidacionActivacion { get; set; }
        public virtual Personas UsuarioAlta { get; set; }
        public virtual Personas UsuarioModifica { get; set; }
        public virtual Personas UsuarioBaja { get; set; }
        public string LocalidadJuzgado { get; set; }

    }

    public class TipoBancoEmvargo
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }


    public class EmbargosDTO
    {
        public int Id { get; set; }
        public string DNI { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Tipo { get; set; }
        public string Autos { get; set; }
        public string Cuenta { get; set; }
        public string SubCuenta { get; set; }
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public string MontoTotal { get; set; }
        public string Saldo { get; set; }
        public string Usuario { get; set; }
        public string CBU { get; set; }
        public int EstadoId { get; set; }
        public string Estado { get; set; }
    }
    public class CnsultaEmbargosDTO
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public string Juzgado { get; set; }
        public string Localidad { get; set; }
        public string Expediente { get; set; }
        public string Desde { get; set; }
        public string MontoTotal { get; set; }
        public string CuotaFija { get; set; }
        public string Porcentaje { get; set; }
        public string Autos { get; set; }
    }

}
