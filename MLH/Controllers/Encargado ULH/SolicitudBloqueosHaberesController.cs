using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.IO;
using System;
using Microsoft.AspNetCore.Identity;
using OfficeOpenXml;

namespace MicPersonas20.Controllers
{
    public class SolicitudBloqueosHaberesController : BaseController
    {
        public SolicitudBloqueosHaberesController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index(int LiquidacionId)
        {
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).Where(x => x.Tipo.Principal==true && (x.FechaPublicacionULH != null || x.FechaPublicacionDGAF!=null)).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            if (LiquidacionId == 0)
            {
                LiquidacionId = Context.LiquidacionesMensuales.Where(x => x.Tipo.Principal==true && x.FechaCierreBloqueos>DateTime.Now).OrderByDescending(x => x.Periodo).FirstOrDefault().Id;
            }
            ViewBag.LiquidacionNombre = Context.LiquidacionesMensuales.Find(LiquidacionId).Nombre;
            ViewBag.LiquidacionId = LiquidacionId;
            Response.Cookies.Append("LiquidacionIdMensual", LiquidacionId.ToString());
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && x.FechaCierreBloqueos > DateTime.Now).OrderBy(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            if (liquidacion == null)
            {
                AddPageAlerts(PageAlertType.Error, "Periodo Cerrado - Proximamente se Habilitara la Subida del Proximo Periodo!!!");
                ViewBag.PermiteAgregar = false;
            }
            else
            {
                AddPageAlerts(PageAlertType.Warning, "Cierre de Solicitudes de Bloqueo del Periodo " + liquidacion.Nombre + ": " + Convert.ToDateTime(liquidacion.FechaCierreBloqueos).ToString("ddHHmmMMMyy").ToUpper());
                ViewBag.PermiteAgregar = true;
            }
            return View();
        }

        [ValidarPermisos]
        public IActionResult BloqueosDataTable(int liquidacionId)
        {
            var usuario = _common.TraePersona();
            var bloqueos = Context.Bloqueos.Where(x => x.FechaBaja==null && x.Solicitante!=null &&  x.Liquidacion.Id == liquidacionId  && (x.Persona.Unidad.ULH.Id==usuario.Unidad.ULH.Id || usuario.NivelEjercito==true || usuario.EsAdministrador==true)).Select(x => new BloqueosDTO { Id = x.Id, Apellido = x.Persona.Apellido, Concepto = x.Concepto.Nombre, Grado = x.Persona.Categoria.Abreviatura, Importe = x.Importe, Nombres = x.Persona.Nombres, DNI = x.Persona.DNI.ToString(),ConDocumentacion=x.ConDocumentacion(),Motivo=x.Motivo,Solicitado=x.Solicitado,Estado=x.Persona.Baja==null?"Pendiente":"Ejecutado",EstadoId = x.Persona.Baja == null ? 1 : 2}).OrderBy(x => x.EstadoId).ThenBy(x => x.Solicitado);
            Response.Cookies.Append("LiquidacionIdMensual", liquidacionId.ToString());
            return DataTable(bloqueos);
        }
        [ValidarPermisos]
        public ActionResult _Create(int liquidacionId)
        {
            ViewBag.TiposBajas = Context.TiposBajas.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var bloqueo = new Bloqueos();
            bloqueo.Liquidacion = Context.LiquidacionesMensuales.Find(liquidacionId);
            return PartialView(bloqueo);
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(Bloqueos bloqueo, int LiquidacionId, int ConceptoId, Int64 PersonaId)
        {
            bloqueo.Id = 0;
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && x.FechaCierreBloqueos > DateTime.Now).OrderBy(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            bloqueo.Liquidacion = liquidacion;
            bloqueo.Persona = Context.Personas.Find(PersonaId);
            bloqueo.Solicitado = DateTime.Now;
            bloqueo.Solicitante = _common.TraePersona();
            bloqueo.TipoBaja = Context.TiposBajas.Find(bloqueo.TipoBaja.Id);
            var existente = Context.Bloqueos.FirstOrDefault(x => x.Persona.Id == PersonaId && x.Liquidacion.Id == LiquidacionId && x.FechaBaja == null && x.Concepto.Id==ConceptoId);
            if (existente != null)
            {
                AddPageAlerts(PageAlertType.Error, "Baja Ya Existente Controle la Carga!!!");
                return RedirectToAction("Index", "BloqueosHaberes", new { LiquidacionId = LiquidacionId });
            }
            var haber = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == LiquidacionId && x.Persona.Persona.Id == PersonaId).Sum(x => x.Importe * (x.Concepto.Signo == 1 ? 1 : x.Concepto.Signo==2 ? -1 : 0));
            bloqueo.Concepto = null;
            if (bloqueo.BajaPersonaReal < bloqueo.Liquidacion.FechaPeriodoInicio)
            {
                bloqueo.BajaPersona = bloqueo.Liquidacion.FechaPeriodoInicio.AddDays(-1);
            }
            else
            {
                bloqueo.BajaPersona = bloqueo.BajaPersonaReal;
            }
            Context.Bloqueos.Add(bloqueo);
            var persona = bloqueo.Persona;
            persona.Baja = bloqueo.BajaPersonaReal;
            persona.TipoBaja = bloqueo.TipoBaja;
            persona.BajaReal = bloqueo.BajaPersonaReal;
            persona.NumeroResolucionBaja = bloqueo.Motivo;
            Context.Personas.Update(persona);
            var evento=new PersonasEventos();
            evento.IP = HttpContext.Connection.RemoteIpAddress.ToString();
            evento.Persona = persona;
            evento.Usuario = _common.TraePersona();
            evento.Autorizable= false;
            evento.Descripcion = "Baja desde S1 - Fecha: " + Convert.ToDateTime(persona.Baja).ToString("dd/MM/yyyy") + " - Fecha Real: " + Convert.ToDateTime(persona.BajaReal).ToString("dd/MM/yyyy")+" - Tipo Baja: "+persona.TipoBaja.Nombre+" - Referencia: "+persona.NumeroResolucionBaja;
            evento.FechaHora=DateTime.Now;
            evento.Tipo = Context.TiposEventos.Find(18);
            Context.PersonasEventos.Add(evento);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente la Baja!!!!");
            return RedirectToAction("Index", "SolicitudBloqueosHaberes", new { LiquidacionId = LiquidacionId });
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            var bloqueo = Context.Bloqueos.Find(id);
            bloqueo.FechaBaja = DateTime.Now;
            Context.Bloqueos.Update(bloqueo);
            Context.SaveChanges();
            return RedirectToAction(nameof(Index), new { LiquidacionId = bloqueo.Liquidacion.Id });
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            ViewBag.TiposBajas = Context.TiposBajas.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(Context.Bloqueos.Find(id));
        }
        [HttpPost]
        [ValidarPermisos]
        public async Task<ActionResult> _Edit(Bloqueos bloqueo, int ConceptoId, Int64 PersonaId)
        {
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && x.FechaCierreBloqueos > DateTime.Now).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            if (liquidacion==null)
            {
                AddPageAlerts(PageAlertType.Error, "Periodo Cerrado - No se pueden realizar modificaciones!!!");
                return RedirectToAction("Index", "SolicitudBloqueosHaberes", new { LiquidacionId = bloqueo.Liquidacion.Id });
            }
            var d = Context.Bloqueos.Find(bloqueo.Id);
            if (PersonaId!=0)
            {
                d.Persona = Context.Personas.Find(PersonaId);
            }
            d.Motivo = bloqueo.Motivo;
                d.Concepto = null;
            d.TipoBaja = Context.TiposBajas.Find(bloqueo.TipoBaja.Id);
            d.BajaPersonaReal = bloqueo.BajaPersonaReal;
            if (bloqueo.BajaPersonaReal < bloqueo.Liquidacion.FechaPeriodoInicio)
            {
                d.BajaPersona = d.Liquidacion.FechaPeriodoInicio.AddDays(-1);
            }
            else
            {
                d.BajaPersona = d.BajaPersonaReal;
            }
            Context.Bloqueos.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se modifico corretamente la Baja");
            return RedirectToAction("Index", "SolicitudBloqueosHaberes", new { LiquidacionId = d.Liquidacion.Id });
        }
        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
            var usuario = _common.TraePersona();
            int LiquidacionId = Convert.ToInt32(Request.Cookies["LiquidacionIdMensual"]);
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
                var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id==LiquidacionId && (x.Unidad.ULH.Id==usuario.Unidad.ULH.Id || usuario.NivelEjercito==true || usuario.EsAdministrador==true) && x.Persona.Apellido.Contains(apellido) && x.Persona.Nombres.Contains(nombres)).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Persona.Apellido.Trim()}, {x.Persona.Nombres.Trim()}",
                    Value = x.Persona.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == LiquidacionId && (x.Unidad.ULH.Id == usuario.Unidad.ULH.Id || usuario.NivelEjercito == true || usuario.EsAdministrador == true) && x.Persona.DNI == DNI).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Persona.Apellido.Trim()}, {x.Persona.Nombres.Trim()}",
                    Value = x.Persona.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }

        [ValidarPermisos]
        public IActionResult _TraeImporte(int personaid, int liquidacionid)
        {
            Bloqueos bloqueo = new Bloqueos();
            if (personaid > 0)
            {
                var haber = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == liquidacionid && x.Persona.Persona.Id == personaid).Sum(x => x.Importe * (x.Concepto.Signo == 1 ? 1 : x.Concepto.Signo == 2 ? -1 : 0));
                bloqueo.Importe = haber;
            }
            return PartialView(bloqueo);
        }

        [ValidarPermisos]
        public IActionResult SubeDocumento(int Id)
        {
            var bloqueo = Context.Bloqueos.Find(Id);
            return PartialView(bloqueo);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult SubeDocumento(Bloqueos bloqueo, IFormFile documentacion)
        {
            var bloqueoactualiza = Context.Bloqueos.Find(bloqueo.Id);
            bloqueoactualiza.DocumentacionRespaldatoria = common.CargaDocumento(documentacion);
            Context.Bloqueos.Update(bloqueoactualiza);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Documentacion Respaldatoria Actualizada!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public ActionResult BajaDocumento(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult VerDocumento(int Id)
        {
            return new FileContentResult(Context.Bloqueos.Find(Id).DocumentacionRespaldatoria, "application/pdf");
        }
        [ValidarPermisos]
        public ActionResult Descarga(int Id)
        {
            return File(Context.Bloqueos.Find(Id).DocumentacionRespaldatoria, "application/pdf");
        }
    }
}