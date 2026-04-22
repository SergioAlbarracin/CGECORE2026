using System;
using System.Collections.Generic;

namespace DAL.Models
{
    public class Usuarios
    {
        public Int32 Id { get; set; }
        public string FullName { get; set; }
        public string Mail { get; set; }
        public Int32 Perfil { get; set; }
        public bool EnMicPersonas20 { get; set; }
        public Int32 DNI { get; set; }
        public string Password { get; set; }
        public int Escalafon { get; set; }
    }
    public class Grados
    {
        public Int32 Id { get; set; }
        public string Nombre { get; set; }
        public decimal PorcentajeViatico { get; set; }

    }

    public class Perfiles
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public bool Entidad { get; set; }
        public bool Unidad { get; set; }
        public bool LDAP { get; set; }
        public bool CGE { get; set; }
        public int Nivel { get; set; }
        public bool Local { get; set; }
        public bool MenuPersona { get; set; }
        public bool MenuEntidades { get; set; }
        public bool MenuEntidadesCierre { get; set; }
        public bool MenuULH { get; set; }
        public bool VerConId { get; set; }
        public bool MenuAdministrador { get; set; }
        public bool MenuSCD { get; set; }
        public bool MenuCGE { get; set; }
        public virtual Modulos Sistema {get;set;}
        public bool LiquidaHaberes { get; set; }
        public bool NivelEjercito { get; set; }
        public bool DiferenciaConceptosReciboAparte { get; set; }
        public virtual EstadosPrestamos Estado { get; set; }
    }
    public class PerfilesSAF
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int ModuloId { get; set; }
        public int Nivel { get; set; }
        public bool Local { get; set; }
        public bool MenuViaticos { get; set; }
        public bool MenuDocumentos { get; set; }
        public bool MenuCGE { get; set; }
        public bool MenuAdministrador { get; set; }
    }
    public class PerfilesPersonas
    {
        public int Id { get; set; }
        public virtual Personas Persona { get; set; }
        public virtual Perfiles Perfil { get; set; }
    }
    public class Modulos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public virtual List<SubMenues> SubMenues { get; set; }
    }
    public class OpcionesMenu
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public virtual SubMenues SubMenu { get; set; }
        public string Icono { get; set; }
        public string Metodo { get; set; }
        public string Parametros { get; set; }
    }

    public class SubMenues
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Icono { get; set; }
        public virtual Modulos Modulo { get; set; }
        public virtual List<OpcionesMenu> OpcionesMenu { get; set; }
        public int Orden { get; set; }
    }
    public class SubMenuesDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Icono { get; set; }
        public int Orden { get; set; }
    }
    public class PerfilesOpcionesMenu
    {
        public int Id { get; set; }
        public virtual Perfiles Perfil { get; set; }
        public virtual OpcionesMenu OpcionMenu { get; set; }
    }
}