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
    public class UbicacionesGeograficasController : BaseController
    {
        public UbicacionesGeograficasController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult UbicacionesGeograficasDataTable()
        {
            //var persona = _common.TraePersona();
            var ubicacionesGeograficas = Context.UbicacionesGeograficas.Where(x => x.FechaBaja == null).OrderBy(x => x.Codigo);
            return DataTable(ubicacionesGeograficas);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {

            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(UbicacionesGeograficas ubicacionesGeograficas)
        {
            try
            {

                ModelState.Remove("Id");

                if (ModelState.IsValid)
                {
                    Context.UbicacionesGeograficas.Add(ubicacionesGeograficas);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se cargo correctamente la Ubicación Geográfica");
                    return RedirectToAction("Index", "UbicacionesGeograficas");
                }
                else
                {
                    return PartialView(ubicacionesGeograficas);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al agregar la Ubicación Geográfica. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "UbicacionesGeograficas");
            }
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            try
            {
                var ubicacionGeografica = Context.UbicacionesGeograficas.Find(id);
                ubicacionGeografica.Codigo = null;
                Context.UbicacionesGeograficas.Update(ubicacionGeografica);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("Index", "UbicacionesGeograficas");
            }
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            var ubicacionGeografica = Context.UbicacionesGeograficas.Find(id);
            return PartialView(ubicacionGeografica);
        }
        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Edit(UbicacionesGeograficas ubicacionesGeograficas)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var d = Context.UbicacionesGeograficas.Find(ubicacionesGeograficas.Id);
                    d.Codigo = ubicacionesGeograficas.Codigo;
                    d.Nombre = ubicacionesGeograficas.Nombre;
                    Context.UbicacionesGeograficas.Update(d);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se modifico corretamente la Ubicación Geográfica");
                    return RedirectToAction("Index", "UbicacionesGeograficas");
                }
                else
                {
                    return PartialView(ubicacionesGeograficas);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al modificar la Ubicación Geográfica. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "Ubicación Geográfica");
            }
        }

    }
}
