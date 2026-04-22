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
    public class BloqueosEmbargosController : BaseController
    {
        public BloqueosEmbargosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index(int LiquidacionId)
        {
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).Where(x => x.FechaPublicacionDGAF != null).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            if (LiquidacionId == 0)
            {
                LiquidacionId = Context.LiquidacionesMensuales.Where(x => x.FechaPublicacionDGAF != null).OrderByDescending(x => x.Periodo).FirstOrDefault().Id;
            }
            ViewBag.LiquidacionNombre = Context.LiquidacionesMensuales.Find(LiquidacionId).Nombre;
            ViewBag.LiquidacionId = LiquidacionId;
            Response.Cookies.Append("LiquidacionId", LiquidacionId.ToString());
            return View();
        }

        [ValidarPermisos]
        public IActionResult BloqueosDataTable(int liquidacionId)
        {
            var bloqueos = Context.Bloqueos.Where(x => x.Embargos==true && x.Liquidacion.Id == liquidacionId && x.FechaBaja == null).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new BloqueosDTO { Id = x.Id, Apellido = x.Persona.Apellido, Concepto = x.Concepto.Nombre, Grado = x.Persona.Categoria.Nombre, Importe = x.Importe, Nombres = x.Persona.Nombres, DNI = x.Persona.DNI.ToString() });
            Response.Cookies.Append("LiquidacionId", liquidacionId.ToString());
            return DataTable(bloqueos);
        }
        [ValidarPermisos]
        public ActionResult _Create(int liquidacionId)
        {
            ViewBag.Conceptos = Context.ConceptosHaberes.Where(x => x.Codigo==921 || x.Codigo==922).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString()+g.SubCodigo + " - " + g.Nombre, Value = g.Id.ToString() });
            var bloqueo = new Bloqueos();
            bloqueo.Liquidacion = Context.LiquidacionesMensuales.Find(liquidacionId);
            return PartialView(bloqueo);
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(Bloqueos bloqueo, int LiquidacionId, int ConceptoId, int PersonaId)
        {
            if (ConceptoId==null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar Concepto A Bloquear!!!");
                return RedirectToAction("Index", "BloqueosEmbargos", new { LiquidacionId = LiquidacionId });
            }
            bloqueo.Id = 0;
            bloqueo.Embargos = true;
            bloqueo.Concepto = Context.ConceptosHaberes.Find(ConceptoId);
            bloqueo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
            bloqueo.Embargo = Context.PersonasEmbargos.Find(PersonaId);
            bloqueo.Persona =bloqueo.Embargo.Persona;
            bloqueo.Aprobado = DateTime.Now;
            bloqueo.Aprobador = _common.TraePersona();
            var existente = Context.Bloqueos.FirstOrDefault(x => x.Persona.Id == PersonaId && x.Liquidacion.Id == LiquidacionId && x.FechaBaja == null && x.Concepto.Id==ConceptoId);
            if (existente != null)
            {
                AddPageAlerts(PageAlertType.Error, "Bloqueo Ya Existente Controle la Carga!!!");
                return RedirectToAction("Index", "BloqueosEmbargos", new { LiquidacionId = LiquidacionId });
            }
            var haber = Context.LiquidacionesRenglones.FirstOrDefault(x => x.Concepto.Id==ConceptoId && x.Liquidacion.Id == LiquidacionId && x.Embargo.Id == PersonaId);
            if (bloqueo.Importe > haber.Importe)
            {
                AddPageAlerts(PageAlertType.Error, "Bloqueo Excede el Importe de: " + haber.ToString() + " Controle la Carga!!!");
                return RedirectToAction("Index", "BloqueosEmbargos", new { LiquidacionId = LiquidacionId });
            }
            else
            {
                haber.ImporteBloqueado = bloqueo.Importe;
                Context.LiquidacionesRenglones.Update(haber);
            }
            Context.Bloqueos.Add(bloqueo);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Bloqueo");
            return RedirectToAction("Index", "BloqueosEmbargos", new { LiquidacionId = LiquidacionId });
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
            ViewBag.Conceptos = Context.ConceptosHaberes.Where(x => x.Codigo == 921 || x.Codigo == 922).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + g.SubCodigo + " - " + g.Nombre, Value = g.Id.ToString() });
            return PartialView(Context.Bloqueos.Find(id));
        }
        [HttpPost]
        [ValidarPermisos]
        public async Task<ActionResult> _Edit(Bloqueos bloqueo, int ConceptoId, int PersonaId)
        {
            var d = Context.Bloqueos.Find(bloqueo.Id);
            if (PersonaId!=0)
            {
                d.Embargo = Context.PersonasEmbargos.Find(PersonaId);
                d.Persona = d.Embargo.Persona;
            }
            d.Motivo = bloqueo.Motivo;
            d.Importe = bloqueo.Importe;
            d.Aprobado = DateTime.Now;
            d.Aprobador = _common.TraePersona();
            d.Concepto = Context.ConceptosHaberes.Find(ConceptoId);
            d.Tesoreria = bloqueo.Tesoreria;
            Context.Bloqueos.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se modifico corretamente el Bloqueo de Embargo");
            return RedirectToAction("Index", "BloqueosEmbargos", new { LiquidacionId = d.Liquidacion.Id });
        }
        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
            int LiquidacionId = Convert.ToInt32(Request.Cookies["LiquidacionId"]);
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
                var personas = Context.LiquidacionesRenglones.Where(x => x.Embargo!=null && x.Liquidacion.Id==LiquidacionId && x.Persona.Persona.Apellido.Contains(apellido) && x.Persona.Persona.Nombres.Contains(nombres)).Select(x => new
                {
                    Text = $"{x.Persona.Categoria.Abreviatura.Trim()} {x.Persona.Persona.Apellido.Trim()}, {x.Persona.Persona.Nombres.Trim()}",
                    Value = x.Embargo.Id,
                    Subtext = $"{x.Embargo.Cuenta.ToString()} - {x.Embargo.SubCuenta.ToString()} - {x.Embargo.Autos}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.LiquidacionesRenglones.Where(x => x.Embargo!=null && x.Liquidacion.Id==LiquidacionId && x.Persona.Persona.DNI == DNI).Select(x => new
                {
                    Text = $"{x.Persona.Categoria.Abreviatura.Trim()} {x.Persona.Persona.Apellido.Trim()}, {x.Persona.Persona.Nombres.Trim()}",
                    Value = x.Embargo.Id,
                    Subtext = $"{x.Embargo.Cuenta.ToString()} - {x.Embargo.SubCuenta.ToString()} - {x.Embargo.Autos}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }

        [ValidarPermisos]
        public IActionResult _Reporte(int liquidacionId)
        {
            ViewBag.Id = liquidacionId;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeBloqueos(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var reporte = common.Reporting("BloqueosEmbargos", parametros, "PDF", Context);
            return new FileContentResult(reporte, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _TraeImporte(int personaid,int liquidacionid)
        {
            Bloqueos bloqueo = new Bloqueos();
             if (personaid>0)
            {
                var haber = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == liquidacionid && x.Persona.Id == personaid).Sum(x => x.Importe * (x.Concepto.Signo == 1 ? 1 : x.Concepto.Signo==2? -1 : 0));
                bloqueo.Importe = haber;
            }
            return PartialView(bloqueo);
        }
    }
}