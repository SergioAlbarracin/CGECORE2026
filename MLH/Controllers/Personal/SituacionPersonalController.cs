using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using PDFtoImage;
using System.Linq;
using static MicPersonas20.common;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System;
using DAL.Security;
using Microsoft.AspNetCore.Identity;
using System.IO;
using OfficeOpenXml;
using System.Collections.Generic;
using Microsoft.CodeAnalysis.VisualBasic.Syntax;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Logical;
using Microsoft.CodeAnalysis.Options;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;

namespace MicPersonas20.Controllers
{
    public class SituacionPersonalController : BaseController
    {
        public SituacionPersonalController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            if (Request.Cookies["SeleccionFiltroLegajos"] == null)
            {
                Response.Cookies.Append("SeleccionFiltroLegajos", "1");
            }
            var vm = new MiViewModel
            {
                IdSeleccionado = Convert.ToInt32(Request.Cookies["SeleccionFiltroLegajos"]),
                Opciones = new List<SelectListItem>
                {
                        new SelectListItem{ Value="1", Text="Solo Activos"},
                        new SelectListItem{ Value="2", Text="Solo de Baja"},
                        new SelectListItem{ Value="4", Text="Todos"}
                }
            };
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (x.FechaCierreCargaNovedades > DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            ViewBag.PermiteAgregar = true;
            return View(vm);
        }
        [ValidarPermisos]
        public IActionResult LegajosDataTable(int EstadoId, Int64 Personaid)
        {
            Response.Cookies.Append("SeleccionFiltroLegajos", EstadoId.ToString());
            int liquidacionpermitidaid = 0;
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (x.FechaCierreCargaNovedades > DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            var persona = _common.TraePersona();
            ViewBag.NivelEjercito =false;
            if (persona.NivelEjercito==true || persona.EsAdministrador==true)
            {
                ViewBag.NivelEjercito = true;
            }
            if (liquidacion != null)
            {
                liquidacionpermitidaid = liquidacion.Id;
            }
            else
            {
                if (persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true)
                {
                    liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
                    liquidacionpermitidaid = liquidacion.Id;
                }
            }
            bool NivelEjercito = false;
            if (persona.Perfil.NivelEjercito == true || persona.EsAdministrador == true)
            {
                NivelEjercito = true;
            }
            if (persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true)
            {
                var personas = Context.Personas.Where(x => (x.NOU>0 || EstadoId==3 || EstadoId==4) && (Personaid == 0 || x.Id == Personaid) && x.Categoria.LiquidaHaberes == true && (EstadoId == 4 || (EstadoId == 1 && x.Baja == null && x.FechaAltaProvisoria == null) || (EstadoId == 2 && x.Baja != null && x.FechaAltaProvisoria == null) || (EstadoId == 3 && x.FechaAltaProvisoria != null && x.Baja == null))).OrderBy(x => x.Apellido).ThenBy(x => x.Nombres).Select(x => new LegajosDTO { UltimaActualizacionDDJJ = x.UltimaActualizacionDDJJ == null ? "Sin Actualizacion" : ("Actualizado el "+Convert.ToDateTime(x.UltimaActualizacionDDJJ).ToString("dd/MM/yyyy")), Provisoria = x.FechaAltaProvisoria == null ? "" : Convert.ToDateTime(x.FechaAltaProvisoria).ToString("dd/MM/yyyy"), NivelEjercito=NivelEjercito, NOU = x.NOU.ToString(), Apellido = x.Apellido, Categoria = x.Categoria.CodigoCGE.ToString() + "-" + x.Categoria.Abreviatura, Unidad = x.Unidad.Codigo.ToString() + " - " + x.Unidad.Abreviatura, DNI = x.DNI.ToString(), FechaIngreso = x.FechaIngreso, Id = x.Id, CantidadCCD = x.CantidadPersonasCCD == 0 ? 1 : x.CantidadPersonasCCD, Nombres = x.Nombres, PermiteEditar = liquidacionpermitidaid > 0 ? true : false, PermiteLiquidar = true, Baja = x.Baja == null ? "" : Convert.ToDateTime(x.Baja).ToString("dd/MM/yyyy"), EstadoProvisoriaId=(x.FechaAltaProvisoria==null && persona.Perfil.NivelEjercito==true)?0:1 });
                return DataTable(personas);
            }
            else
            {
                bool solounidad = false;
                if (persona.Unidad.ULH.Codigo == persona.Unidad.Codigo)
                {
                    solounidad = true;
                }
                var personas = Context.Personas.Where(x => x.NOU > 0 && x.FechaAltaProvisoria == null && (Personaid == 0 || x.Id == Personaid) && x.Categoria.LiquidaHaberes == true && ((x.Unidad.ULH.Id == persona.Unidad.ULH.Id && solounidad == false) || (x.Unidad.Id == persona.Unidad.Id && solounidad == true) || persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true) && (EstadoId == 4 || (EstadoId == 1 && x.Baja == null && x.FechaAltaProvisoria == null) || (EstadoId == 2 && x.Baja != null && x.FechaAltaProvisoria == null) || (EstadoId == 3 && x.FechaAltaProvisoria != null && x.Baja == null))).OrderBy(x => x.Apellido).ThenBy(x => x.Nombres).Select(x => new LegajosDTO { UltimaActualizacionDDJJ = x.UltimaActualizacionDDJJ == null ? "Sin Actualizacion" : ("Actualizado el " + Convert.ToDateTime(x.UltimaActualizacionDDJJ).ToString("dd/MM/yyyy")), Provisoria = x.FechaAltaProvisoria == null ? "" : Convert.ToDateTime(x.FechaAltaProvisoria).ToString("dd/MM/yyyy"), NOU = x.NOU.ToString(), NivelEjercito = NivelEjercito, Apellido = x.Apellido, Categoria = x.Categoria.CodigoCGE.ToString() + "-" + x.Categoria.Abreviatura, Unidad = x.Unidad.Codigo.ToString() + " - " + x.Unidad.Abreviatura, DNI = x.DNI.ToString(), FechaIngreso = x.FechaIngreso, Id = x.Id, CantidadCCD = x.CantidadPersonasCCD == 0 ? 1 : x.CantidadPersonasCCD, Nombres = x.Nombres, PermiteEditar = liquidacionpermitidaid > 0 ? true : false, PermiteLiquidar = false, Baja = x.Baja == null ? "" : Convert.ToDateTime(x.Baja).ToString("dd/MM/yyyy"), EstadoProvisoriaId = (x.FechaAltaProvisoria == null && persona.Perfil.NivelEjercito == true) ? 0 : 1 });
                return DataTable(personas);
            }
        }

        [ValidarPermisos]
        public ActionResult _Edit(long id)
        {
            var persona = _common.TraePersona();
            var usuario = Context.Personas.Find(id);
            ViewBag.ZonaEspecifica = persona.Unidad.PermiteZonaEspecifica == true;
            ViewBag.PermiteModificar = true;
            int liquidacionpermitidaid = 0;
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (x.FechaCierreCargaNovedades > DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            if (liquidacion != null)
            {
                liquidacionpermitidaid = liquidacion.Id;
            }
            else
            {
                if (persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true)
                {
                    liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
                    liquidacionpermitidaid = liquidacion.Id;
                }
                else
                {
                    liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (x.FechaCierreBloqueos > DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
                    liquidacionpermitidaid = liquidacion.Id;
                }
            }
            ViewBag.PermiteEditar = liquidacionpermitidaid;
            return PartialView(usuario);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Edit(Personas usuario)
        {
            var persona = _common.TraePersona();
            var d = Context.Personas.Find(usuario.Id);
            string modificaciones = "";
            if (usuario.DisponibilidadDesde != d.DisponibilidadDesde)
            {
                modificaciones += "Disponibilidad Desde: " + Convert.ToDateTime(d.DisponibilidadDesde).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.DisponibilidadDesde).ToString("dd/MM/yyyy") + " - ";
            }
            d.DisponibilidadDesde = usuario.DisponibilidadDesde;
            if (usuario.DisponibidadHasta != d.DisponibidadHasta)
            {
                modificaciones += "Disponibilidad Hasta: " + Convert.ToDateTime(d.DisponibidadHasta).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.DisponibidadHasta).ToString("dd/MM/yyyy") + " - ";
            }
            d.DisponibidadHasta= usuario.DisponibidadHasta;
            if (usuario.ComisionDesde != d.ComisionDesde)
            {
                modificaciones += "Comision Desde: " + Convert.ToDateTime(d.ComisionDesde).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.ComisionDesde).ToString("dd/MM/yyyy") + " - ";
            }
            d.ComisionDesde = usuario.ComisionDesde;
            if (usuario.ComisionHasta != d.ComisionHasta)
            {
                modificaciones += "Comision Hasta: " + Convert.ToDateTime(d.ComisionHasta).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.ComisionHasta).ToString("dd/MM/yyyy") + " - ";
            }
            d.ComisionHasta = usuario.ComisionHasta;
            if (usuario.PasivadDesde != d.PasivadDesde)
            {
                modificaciones += "Pasiva Desde: " + Convert.ToDateTime(d.PasivadDesde).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.PasivadDesde).ToString("dd/MM/yyyy") + " - ";
            }
            d.PasivadDesde = usuario.PasivadDesde;
            if (d.PasivaHasta != usuario.PasivaHasta)
            {
                modificaciones += "Pasiva Hasta: " + Convert.ToDateTime(d.PasivaHasta).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.PasivaHasta).ToString("dd/MM/yyyy") + " - ";
            }
            d.PasivaHasta = usuario.PasivaHasta;
            if (d.LicenciaDesde != usuario.LicenciaDesde)
            {
                modificaciones += "Licencia Desde: " + Convert.ToDateTime(d.LicenciaDesde).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.LicenciaDesde).ToString("dd/MM/yyyy") + " - ";
            }
            d.LicenciaDesde = usuario.LicenciaDesde;
            if (d.LicenciaHasta != usuario.LicenciaHasta)
            {
                modificaciones += "Licencia Hasta: " + Convert.ToDateTime(d.LicenciaHasta).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.LicenciaHasta).ToString("dd/MM/yyyy") + " - ";
            }
            d.LicenciaHasta = usuario.LicenciaHasta;
            Context.Personas.Update(d);
            Context.SaveChanges();
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (x.FechaCierreCargaNovedades >= DateTime.Now || _common.TraePersona().Perfil.CGE == true || _common.TraePersona().EsAdministrador == true || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
            if (liquidacion==null)
            {
                liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (x.FechaCierreBloqueos >= DateTime.Now || _common.TraePersona().Perfil.CGE == true || _common.TraePersona().EsAdministrador == true || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
            }
            var evento = new PersonasEventos();
            evento.Liquidacion = liquidacion;
            evento.Persona = usuario;
            evento.FechaHora = DateTime.Now;
            evento.Tipo = Context.TiposEventos.Find(17);
            evento.Usuario = persona;
            evento.IP = common.TraeIP(Request);
            evento.Descripcion = "Edita Situacion del Personal: " + d.Categoria.Nombre + " - DNI: " + d.DNI.ToString() + " - Apellido y Nombres: " + d.Apellido + ", " + d.Nombres + " " ;
            if (modificaciones.Length > 0)
            {
                evento.Descripcion += " - " + modificaciones;
            }
            evento.Usuario = persona;
            evento.Autorizable = false;
            Context.PersonasEventos.Add(evento);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Situacion Actualizada Correctamente!!!");
            return RedirectToAction("Index", "SituacionPersonal");
        }

        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
            var persona = _common.TraePersona();
            int LiquidacionId = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.FechaPublicacionDGAF != null).Id;
            string apellido = "";
            string nombres = "";
            int DNI = 0;
            Int32.TryParse(Persona.Trim(), out DNI);
            if (DNI == 0)
            {
                if (Persona.Contains(","))
                {
                    apellido = Persona.Split(',')[0].Trim();
                    nombres = Persona.Split(',')[1].Trim();
                }
                else
                {
                    apellido = Persona;
                    nombres = "";
                }
                var personas = Context.Personas.Where(x => x.Categoria.LiquidaHaberes == true && (x.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador == true || persona.Perfil.NivelEjercito==true) && x.FechaAltaProvisoria == null && x.Apellido.Contains(apellido) && x.Nombres.Contains(nombres)).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim() + " - NOU: " + x.NOU.ToString()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.Personas.Where(x => x.Categoria.LiquidaHaberes == true && (x.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador == true || persona.Perfil.NivelEjercito==true) && x.FechaAltaProvisoria == null && x.DNI == DNI).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim() + " - NOU: " + x.NOU.ToString()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
    }
}