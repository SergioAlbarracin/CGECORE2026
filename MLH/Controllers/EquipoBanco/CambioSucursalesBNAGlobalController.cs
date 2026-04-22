using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class CambioSucursalesBNAGlobalController : BaseController
    {
        CreditosService servicio = new CreditosService();
        public CambioSucursalesBNAGlobalController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = _common.TraePersona();
            var lista = new List<SelectListItem>();
            lista.Add(new SelectListItem { Text = "Todos", Value = "1" });
            lista.Add(new SelectListItem { Text = "Solo Solicitados", Value = "2" });
            lista.Add(new SelectListItem { Text = "Solo Aprobados ULH", Value = "3" });
            lista.Add(new SelectListItem { Text = "Solo Rechazados ULH", Value = "4" });
            lista.Add(new SelectListItem { Text = "Solo Ejecutados CGE", Value = "5" });
            ViewBag.Estados = lista;
            ViewBag.Unidades = Context.Unidades.Where(x => x.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador==true).Select(g => new SelectListItem() { Text = "Ver Solo " + g.Nombre, Value = g.Id.ToString() });
            return View();
        }
        [ValidarPermisos]
        public IActionResult AprobacionGlobalDataTable(int EstadoId,int UnidadId)
        {
            Personas persona = _common.TraePersona();
            var solicitudes = Context.PersonasCuentasBancarias.Where(x => x.FechaBaja==null && (EstadoId==1 || (EstadoId==2 && x.FechaULH==null) || (EstadoId==3 && x.AutorizadaULH!=null) || (EstadoId==4 && x.RechazadaULH!=null) || (EstadoId==5 && x.FechaCGE!=null))).OrderByDescending(x => x.Solicitada).Select(x => new CuentasBancariasDTO { Id = x.Id, Solicitada = x.Solicitada, Sucursal = x.Sucursal.Nombre, Estado = x.FechaULH == null ? "Solicitada" : (x.AutorizadaULH != null && x.FechaCGE==null)? "Aprobada ULH" : x.RechazadaULH!=null? "Rechazada ULH"  : "Ejecutada CGE", EstadoId = x.FechaULH == null ? 1 : (x.AutorizadaULH != null && x.FechaCGE==null) ? 2 : x.RechazadaULH != null ? 3 : 4, Apellido=x.Persona.Apellido,DNI=x.Persona.DNI.ToString(),Grado=x.Persona.Categoria.Abreviatura,Nombres=x.Persona.Nombres,Unidad=x.Persona.Unidad.Codigo+" - "+x.Persona.Unidad.Nombre });
            
            return DataTable(solicitudes);
        }
        [ValidarPermisos]
        public IActionResult _VerMapa(int Id)
        {
            var solicitud = Context.PersonasCuentasBancarias.Find(Id);
            return PartialView(solicitud);
        }

        [ValidarPermisos]
        public ActionResult _VerDatosPersona(int id)
        {
            Personas persona = Context.PersonasCuentasBancarias.Find(id).Persona;
            return PartialView(persona);
        }
        [ValidarPermisos]
        public IActionResult _Create()
        {
            ViewBag.Sucursales = Context.SucursalesBNA.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre + " - " + g.Domicilio + " - " + g.Jurisdiccion, Value = g.Id.ToString() }).Distinct().OrderBy(x => x.Value);
            return PartialView();
        }

        [HttpPost]
        [ValidarPermisos]
        public IActionResult _Create(PersonasCuentasBancarias solicitud,Int64 PersonaId)
        {
            solicitud.Sucursal = Context.SucursalesBNA.Find(solicitud.Sucursal.Id);
            solicitud.Persona = Context.Personas.Find(PersonaId);
            solicitud.Solicitada = DateTime.Now;
            solicitud.AutorizadaULH = _common.TraePersona();
            solicitud.FechaULH = DateTime.Now;
            Context.PersonasCuentasBancarias.Add(solicitud);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud de Cambio de Sucursal Solicitada y Autorizada Correctamente!!!");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            var solicitud = Context.PersonasCuentasBancarias.Find(id);
            solicitud.FechaBaja = DateTime.Now;
            Context.PersonasCuentasBancarias.Update(solicitud);
            Context.SaveChanges();
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            ViewBag.Sucursales = Context.SucursalesBNA.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre + " - " + g.Domicilio + " - " + g.Jurisdiccion, Value = g.Id.ToString() }).Distinct().OrderBy(x => x.Value);
            return PartialView(Context.PersonasCuentasBancarias.Find(id));
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _Edit(PersonasCuentasBancarias solicitud, Int64 PersonaId)
        {
            var d = Context.PersonasCuentasBancarias.Find(solicitud.Id);
            if (PersonaId>0)
            {
                d.Persona = Context.Personas.Find(PersonaId);
            }
            d.Sucursal = Context.SucursalesBNA.Find(solicitud.Sucursal.Id);
            d.Observaciones = solicitud.Observaciones;
            Context.PersonasCuentasBancarias.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se modifico corretamente la Solicitud");
            return RedirectToAction("Index");
        }

        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
            int LiquidacionId = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.FechaEmisionRecibo != null && x.Tipo.Id==1).Id;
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
                var personas = Context.Personas.Where(x => Context.LiquidacionesPersonas.Count(z => z.Persona.Id == x.Id && z.Liquidacion.Id == LiquidacionId) > 0 && x.FechaAltaProvisoria == null && x.Apellido.Contains(apellido) && x.Nombres.Contains(nombres)).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.Personas.Where(x => Context.LiquidacionesPersonas.Count(z => z.Persona.Id == x.Id && z.Liquidacion.Id == LiquidacionId) > 0 && x.FechaAltaProvisoria == null && x.DNI == DNI).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
    }
}