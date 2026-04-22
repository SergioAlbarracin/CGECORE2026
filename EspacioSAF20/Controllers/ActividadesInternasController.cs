using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System.Threading.Tasks;
using System;
using DAL.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EspacioSAF20.Controllers
{
    public class ActividadesInternasController : BaseController
    {
        public ActividadesInternasController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context,signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult ActividadesInternasDataTable()
        {
            var persona = _common.TraePersona();
            var actividadesInternas = Context.ActividadesInternas.Where(x => x.SAF.Id == persona.Unidad.SAF.Id && x.FechaBaja == null).OrderBy(x => x.Codigo).Select(x=> new { Codigo = x.Codigo, Nombre = x.Nombre, Id = x.Id });
            return DataTable(actividadesInternas);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            var persona = _common.TraePersona();
            ViewBag.SAF = Context.SAF.Where(x => x.Id == persona.Unidad.SAF.Id).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.Unidades = Context.Unidades.Where(x => x.SAF.Id == persona.Unidad.SAF.Id).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });

            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(ActividadesInternas actividadesInternas)
        {
            try
            {

                ModelState.Remove("Id");

                if (ModelState.IsValid)
                {
                    actividadesInternas.Unidad = Context.Unidades.Find(actividadesInternas.Unidad.Id);
                    actividadesInternas.SAF = Context.SAF.Find(actividadesInternas.SAF.Id);
                    Context.ActividadesInternas.Add(actividadesInternas);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se cargo correctamente la Actividad Interna");
                    return RedirectToAction("Index", "ActividadesInternas");
                }
                else
                {
                    return PartialView(actividadesInternas);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al agregar la Actividad Interna. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "ActividadesInternas");
            }
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            try
            {
                var actividadesInternas = Context.ActividadesInternas.Find(id);
                actividadesInternas.FechaBaja = DateTime.Now;
                Context.ActividadesInternas.Update(actividadesInternas);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("Index", "ActividadesInternas");
            }
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            var persona = _common.TraePersona();
            ViewBag.SAF = Context.SAF.Where(x => x.Id == persona.Unidad.SAF.Id).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.Unidades = Context.Unidades.Where(x => x.SAF.Id == persona.Unidad.SAF.Id).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });
            var ActividadesInternas = Context.ActividadesInternas.Find(id);
            return PartialView(ActividadesInternas);
        }
        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Edit(ActividadesInternas actividadesInternas)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var d = Context.ActividadesInternas.Find(actividadesInternas.Id);
                    d.Codigo = actividadesInternas.Codigo;
                    d.Nombre = actividadesInternas.Nombre;
                    d.Unidad = Context.Unidades.Find(actividadesInternas.Unidad.Id);
                    d.SAF = Context.SAF.Find(actividadesInternas.SAF.Id);
                    Context.ActividadesInternas.Update(d);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se modifico corretamente la Actividad Interna");
                    return RedirectToAction("Index", "ActividadesInternas");
                }
                else
                {
                    return PartialView(actividadesInternas);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al modificar la Actividad Interna. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "ActividadInternas");
            }
        }
       
    }
}
