using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class ConsultasController : BaseController
    {
        ConsultasService servicio = new ConsultasService();
        public ConsultasController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult ConsultasDataTable()
        {
            var consultas = servicio.TraeConsultas(User.Identity.Name).OrderByDescending(x => x.FechaHora).AsQueryable();
            return DataTable(consultas);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            ViewBag.Motivos = servicio.TraeMotivosConsultas().Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Create(Consultas consulta)
        {
            servicio.InsertaConsulta(consulta, User.Identity.Name);
            return RedirectToAction("Index", "Consultas");
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            ViewBag.Motivos = servicio.TraeMotivosConsultas().Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(servicio.TraeConsulta(id));
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Edit(Consultas consulta)
        {
            servicio.ActualizaConsulta(consulta);
            return RedirectToAction("Index", "Consultas");
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            servicio.EliminaConsulta(id);
            return RedirectToAction(nameof(Index));
        }
    }
}