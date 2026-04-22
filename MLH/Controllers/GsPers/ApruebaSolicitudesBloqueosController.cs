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
    public class ApruebaSolicitudesBloqueosController : BaseController
    {
        public ApruebaSolicitudesBloqueosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index(int LiquidacionId)
        {
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).Where(x => x.Tipo.Principal==true && x.FechaPublicacionULH != null).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            if (LiquidacionId == 0)
            {
                LiquidacionId = Context.LiquidacionesMensuales.Where(x => x.Tipo.Principal==true).OrderByDescending(x => x.Periodo).FirstOrDefault().Id;
            }
            ViewBag.LiquidacionNombre = Context.LiquidacionesMensuales.Find(LiquidacionId).Nombre;
            ViewBag.LiquidacionId = LiquidacionId;
            Response.Cookies.Append("LiquidacionIdMensual", LiquidacionId.ToString());
            return View();
        }

        [ValidarPermisos]
        public IActionResult BloqueosDataTable(int liquidacionId)
        {
            var usuario = _common.TraePersona();
            var bloqueos = Context.Bloqueos.Where(x => x.Persona != null && x.Solicitante != null && x.Liquidacion.Id == liquidacionId && x.FechaBaja == null && (x.Persona.Unidad.ULH.Id == usuario.Unidad.ULH.Id || usuario.Perfil.NivelEjercito == true || usuario.EsAdministrador == true)).Select(x => new BloqueosDTO { Id = x.Id,Unidad=x.Persona.Unidad.Codigo+" - "+x.Persona.Unidad.Nombre, Apellido = x.Persona.Apellido, Concepto = x.Concepto == null ? "" : x.Concepto.Nombre, Grado = x.Persona.Categoria.Abreviatura, Importe = x.Importe, Nombres = x.Persona.Nombres, DNI = x.Persona.DNI.ToString(), EstadoId = 0, Estado = x.Estado(), ConDocumentacion = x.ConDocumentacion(), Motivo = x.Motivo, Solicitado = x.Solicitado, NOU = x.Persona.NOU.ToString(), BajaReal = x.BajaPersonaReal, TipoBaja = x.TipoBaja == null ? "" : x.TipoBaja.Nombre }).OrderBy(x => x.EstadoId).ThenBy(x => x.Solicitado);
            Response.Cookies.Append("LiquidacionIdMensual", liquidacionId.ToString());
            return DataTable(bloqueos);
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
        [ValidarPermisos]
        public IActionResult _RechazaBloqueo(int Id)
        {
            var bloqueo = Context.Bloqueos.Find(Id);
            return PartialView(bloqueo);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _RechazaBloqueo(Bloqueos bloqueo)
        {
            var persona = _common.TraePersona();
            var bloqueoactualizar = Context.Bloqueos.Find(bloqueo.Id);
            bloqueoactualizar.Aprobador = persona;
            bloqueoactualizar.Rechazado = DateTime.Now;
            bloqueoactualizar.MotivoRechazo = bloqueo.MotivoRechazo;
            bloqueoactualizar.Haberes = false;
            Context.Bloqueos.Update(bloqueoactualizar);
            var personabloquear = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == bloqueoactualizar.Liquidacion.Id && x.Persona.Id == bloqueoactualizar.Persona.Id);
            personabloquear.Bloqueado = false;
            Context.LiquidacionesPersonas.Update(personabloquear);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Bloqueo Rechazado Correctamente!!!");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult Aprueba(int Id)
        {
            var persona = _common.TraePersona();
            var bloqueoactualizar = Context.Bloqueos.Find(Id);
            bloqueoactualizar.Aprobador = persona;
            bloqueoactualizar.Aprobado = DateTime.Now;
            bloqueoactualizar.Haberes = true;
            Context.Bloqueos.Update(bloqueoactualizar);
            var personabloquear = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == bloqueoactualizar.Liquidacion.Id && x.Persona.Id == bloqueoactualizar.Persona.Id);
            personabloquear.Bloqueado = true;
            Context.LiquidacionesPersonas.Update(personabloquear);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Bloqueo Aprobado Correctamente!!!");
            return RedirectToAction("Index");
        }
    }
}