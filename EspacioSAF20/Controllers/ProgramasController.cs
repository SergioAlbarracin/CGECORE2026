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
    public class ProgramasController : BaseController
    {
        public ProgramasController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context,signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult ProgramasDataTable()
        {
            var persona = _common.TraePersona();
            var programas = Context.Programas.Where(x => x.FechaBaja == null).OrderBy(x => x.Codigo);
            return DataTable(programas);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(Programas programas)
        {
            try
            {

                ModelState.Remove("Id");

                if (ModelState.IsValid)
                {
                    var persona=_common.TraePersona();
                    //programas.SAF = persona.Unidad.SAF;
                    Context.Programas.Add(programas);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Programa");
                    return RedirectToAction("Index", "Programa");
                }
                else
                {
                    return PartialView(programas);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al agregar el Programa. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "Programa");
            }
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            try
            {
                var programas = Context.Programas.Find(id);
                //programas.FechaBaja = DateTime.Now;
                Context.Programas.Update(programas);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("Index", "Programas");
            }
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            var Programas = Context.Programas.Find(id);
            return PartialView(Programas);
        }
        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Edit(Programas programas)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var d = Context.Programas.Find(programas.Id);
                    d.Codigo = programas.Codigo;
                    d.Nombre = programas.Nombre;
                    Context.Programas.Update(d);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se modifico corretamente el Programa");
                    return RedirectToAction("Index", "Programa");
                }
                else
                {
                    return PartialView(programas);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al modificar el Programa. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "Programa");
            }
        }
       
    }
}
