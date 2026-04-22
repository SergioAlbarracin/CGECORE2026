using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using DAL.Security;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class EventosCalendarioController : BaseController
    {
        public EventosCalendarioController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context,signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult EventosCalendarioDataTable()
        {
            var eventos = Context.EventosCalendario.Where(x => x.Modulo.Id == 4).OrderByDescending(x => x.Fecha).Select(x => new EventosCalendarioDTO { Color = x.Color.Nombre, Descripcion = x.Descripcion, Fecha = x.Fecha, Id = x.Id });
            return DataTable(eventos);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            ViewBag.Colores = Context.ColoresEventosCalendario.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Create(EventosCalendario evento)
        {
            evento.Color = Context.ColoresEventosCalendario.Find(evento.Color.Id);
            evento.Modulo = Context.Modulos.Find(4);
            Context.EventosCalendario.Add(evento);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Evento");
            return RedirectToAction("Index", "EventosCalendario");
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            Context.EventosCalendario.Remove(Context.EventosCalendario.Find(id));
            Context.SaveChanges();
            return RedirectToAction("Index", "EventosCalendario");
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            ViewBag.Colores = Context.ColoresEventosCalendario.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var evento = Context.EventosCalendario.Find(id);
            return PartialView(evento);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Edit(EventosCalendario evento)
        {
            var d = Context.EventosCalendario.Find(evento.Id);
            d.Color = Context.ColoresEventosCalendario.Find(evento.Color.Id);
            d.Descripcion = evento.Descripcion;
            d.Fecha = evento.Fecha;
            d.EventoSoloCGE = evento.EventoSoloCGE;
            Context.EventosCalendario.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se modifico corretamente el Evento");
            return RedirectToAction("Index", "EventosCalendario");
        }
    }
}
