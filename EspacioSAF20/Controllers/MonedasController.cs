using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System.Threading.Tasks;
using System;
using DAL.Security;
using Microsoft.AspNetCore.Identity;

namespace EspacioSAF20.Controllers
{
    public class MonedasController : BaseController
    {
        public MonedasController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult MonedasDataTable()
        {
            var persona = _common.TraePersona();
            var monedas = Context.Monedas.Where(x => x.FechaBaja == null).OrderBy(x => x.Codigo);
            return DataTable(monedas);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {

            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(Monedas monedas)
        {
            try
            {

                ModelState.Remove("Id");

                if (ModelState.IsValid)
                {
                    var persona = _common.TraePersona();
                    //monedas.SAF = persona.Unidad.SAF;
                    Context.Monedas.Add(monedas);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "La Moneda Se cargo correctamente");
                    return RedirectToAction("Index", "Monedas");
                }
                else
                {
                    return PartialView(monedas);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al agregar la Moneda. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "Monedas");
            }
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            try
            {
                var monedas = Context.Monedas.Find(id);
                //monedas.FechaBaja = DateTime.Now;
                Context.Monedas.Update(monedas);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("Index", "Monedas");
            }
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            var Monedas = Context.Monedas.Find(id);
            return PartialView(Monedas);
        }
        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Edit(Monedas monedas)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var d = Context.Monedas.Find(monedas.Id);
                    d.Codigo = monedas.Codigo;
                    d.Nombre = monedas.Nombre;
                    Context.Monedas.Update(d);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "La Moneda se modifico corretamente");
                    return RedirectToAction("Index", "Monedas");
                }
                else
                {
                    return PartialView(monedas);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al modificar la Moneda. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "Monedas");
            }
        }

    }
}
