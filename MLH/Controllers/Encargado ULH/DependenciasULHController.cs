using Commons.Models;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System;
using DAL.Security;
using MicPersonas20.Controllers;
using Microsoft.AspNetCore.Identity;

namespace EspacioSAF20.Controllers
{
    public class DependenciasULHController : BaseController
    {
        public DependenciasULHController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult DependenciasULHDataTable()
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt64(User.Identity.Name));
            var firmantes = Context.DependenciasULH.Where(x=>x.FechaBaja==null && x.ULH.Id==persona.Unidad.ULH.Id).OrderBy(x => x.Nombre).Select(x=> new { x.Id,x.Nombre });
            return DataTable(firmantes);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            DependenciasULH firmante = new DependenciasULH();
            return PartialView(firmante);
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(DependenciasULH dependencia)
        {
            try
            {
                ModelState.Remove("Id");
                if (ModelState.IsValid)
                {
                    var persona=Context.Personas.FirstOrDefault(x=>x.DNI== Convert.ToInt64(User.Identity.Name));
                    dependencia.ULH=persona.Unidad.ULH;
                    Context.DependenciasULH.Add(dependencia);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se cargo correctamente la Dependencia");
                    return RedirectToAction("Index", "DependenciasULH");
                }
                else
                {
                    return PartialView(dependencia);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al cargar la Dependencia. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "DependenciasULH");
            }
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            try
            {
                var firmante = Context.DependenciasULH.Find(id);
                firmante.FechaBaja = DateTime.Now;
                Context.DependenciasULH.Update(firmante);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("Index", "DependenciasULH");
            }
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            var firmante = Context.DependenciasULH.Find(id);
            return PartialView(firmante);
        }
        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Edit(DependenciasULH dependencia)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var d = Context.DependenciasULH.Find(dependencia.Id);
                    d.Nombre = dependencia.Nombre; 
                    Context.DependenciasULH.Update(d);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se modifico corretamente la Dependencia");
                    return RedirectToAction("Index", "DependenciasULH");
                }
                else
                {
                    return PartialView(dependencia);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al modificar la Dependencia. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "DependenciasULH");
            }
        }
    }
}
