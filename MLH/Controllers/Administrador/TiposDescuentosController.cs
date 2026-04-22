using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class TiposDescuentosController : BaseController
    {
        public TiposDescuentosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult TiposDescuentosDataTable()
        {
            var tipos = Context.TiposDescuentos.OrderBy(x => x.Nombre);
            return DataTable(tipos);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(TiposDescuentos tipo)
        {
            try
            {
                ModelState.Remove("Id");
                if (ModelState.IsValid)
                {
                    Context.TiposDescuentos.Add(tipo);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Tipo De Descuento");
                    return RedirectToAction("Index", "TiposDescuentos");
                }
                else
                {
                    return PartialView(tipo);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al cargar el Tipo de Descuento. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "TiposDescuentos");
            }
        }
        [ValidarPermisos]
        public IActionResult Delete(int id)
        {
            try
            {
                Context.TiposDescuentos.Remove(Context.TiposDescuentos.Find(id));
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("Index", "TiposDescuentos");
            }
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            return PartialView(Context.TiposDescuentos.Where(s => s.Id == id).First());
        }
        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Edit(TiposDescuentos tipo)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var d = Context.TiposDescuentos.Find(tipo.Id);
                    d.Nombre = tipo.Nombre;
                    Context.TiposDescuentos.Update(d);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se modifico corretamente el Tipo de Descuento");
                    return RedirectToAction("Index", "TiposDescuentos");
                }
                else
                {
                    return PartialView(tipo);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al modificar el Tipo de Descuento. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "TiposDescuentos");
            }
        }
    }
}