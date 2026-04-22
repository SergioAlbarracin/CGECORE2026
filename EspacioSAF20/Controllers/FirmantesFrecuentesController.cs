using Commons.Models;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System;
using DAL.Security;
using Microsoft.AspNetCore.Identity;

namespace EspacioSAF20.Controllers
{
    public class FirmantesFrecuentesController : BaseController
    {
        public FirmantesFrecuentesController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context,signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult FirmantesFrecuentesDataTable()
        {
            var persona = _common.TraePersona();
            var firmantes = Context.FirmantesFrecuentes.Where(x=>x.Baja==null && x.Usuario.Id==persona.Id).OrderBy(x => x.Firmante.Apellido).ThenBy(x=>x.Firmante.Nombres).Select(x=> new FirmantesDTO { Apellido = x.Firmante.Apellido, Nombres = x.Firmante.Nombres, Cargo = x.Cargo, Id = x.Id });
            return DataTable(firmantes);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            FirmantesFrecuentes firmante = new FirmantesFrecuentes();
            return PartialView(firmante);
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(FirmantesFrecuentes firmantefrecuente, Int64 PersonaId)
        {
            try
            {
                ModelState.Remove("Id");
                if (ModelState.IsValid)
                {
                    var persona=_common.TraePersona();
                    var destino=Context.Personas.Find(PersonaId);
                    firmantefrecuente.Firmante = destino;
                    firmantefrecuente.Usuario = persona;
                    Context.FirmantesFrecuentes.Add(firmantefrecuente);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Viatico");
                    return RedirectToAction("Index", "FirmantesFrecuentes");
                }
                else
                {
                    return PartialView(firmantefrecuente);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al cargar el Firmante Frecuente. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "FirmantesFrecuentes");
            }
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            try
            {
                var firmante = Context.FirmantesFrecuentes.Find(id);
                firmante.Baja = DateTime.Now;
                Context.FirmantesFrecuentes.Update(firmante);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("Index", "FirmantesFrecuentes");
            }
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            var firmante = Context.FirmantesFrecuentes.Find(id);
            return PartialView(firmante);
        }
        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Edit(FirmantesFrecuentes firmantefrecuente, Int64 PersonaId)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var d = Context.FirmantesFrecuentes.Find(firmantefrecuente.Id);
                    var persona = _common.TraePersona();
                    if (PersonaId > 0)
                    {
                        var destino = Context.Personas.Find(PersonaId);
                        d.Firmante = destino;
                    }
                    d.Usuario = persona;
                    d.Cargo = firmantefrecuente.Cargo;
                    Context.FirmantesFrecuentes.Update(d);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se modifico corretamente el Firmante");
                    return RedirectToAction("Index", "FirmantesFrecuentes");
                }
                else
                {
                    return PartialView(firmantefrecuente);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al modificar el Firmante. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "FirmantesFrecuentes");
            }
        }
        [ValidarPermisos]
        public async Task<ActionResult> _BuscarPersona(int id)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == id);
            return PartialView(persona);
        }
        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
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
                var personas = Context.Personas.Where(x => x.Apellido.Contains(apellido) && x.Nombres.Contains(nombres)).Select(x => new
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
                var personas = Context.Personas.Where(x => x.DNI == DNI).Select(x => new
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
