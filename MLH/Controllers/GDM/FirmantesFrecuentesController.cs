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

namespace MicPersonas20.Controllers
{
    public class FirmantesFrecuentesController : BaseController
    {
        public FirmantesFrecuentesController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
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
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt64(User.Identity.Name));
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
        public async Task<ActionResult> _Create(FirmantesFrecuentes firmantefrecuente)
        {
            try
            {
                ModelState.Remove("Id");
                if (ModelState.IsValid)
                {
                    var persona=Context.Personas.FirstOrDefault(x=>x.DNI== Convert.ToInt64(User.Identity.Name));
                    var destino=Context.Personas.FirstOrDefault(x => x.DNI == firmantefrecuente.Firmante.DNI);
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
        public async Task<ActionResult> _Edit(FirmantesFrecuentes firmantefrecuente)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var d = Context.FirmantesFrecuentes.Find(firmantefrecuente.Id);
                    var persona = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt64(User.Identity.Name));
                    var destino = Context.Personas.FirstOrDefault(x => x.DNI == firmantefrecuente.Firmante.DNI);
                    d.Firmante = destino;
                    d.Usuario = persona;
                    d.Cargo = firmantefrecuente.Cargo;
                    d.FirmaPropia = firmantefrecuente.FirmaPropia;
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
    }
}
