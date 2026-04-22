using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using DAL.Security;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System;

namespace EspacioSAF20.Controllers
{
    public class MedidoresController : BaseController
    {
        public MedidoresController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context,signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult MedidoresDataTable()
        {
            var medidores = Context.Medidores.Where(x=>x.Unidad.Id==_common.TraePersona().Unidad.Id && x.FechaBaja==null).Select(x=> new MedidoresDTO { Id=x.Id,Nombre=x.Nombre,TipoServicioBasico=x.TipoServicioBasico.Nombre });
            return DataTable(medidores);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            ViewBag.Servicios = Context.ServiciosBasicos.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Create(Medidores medidor)
        {
            medidor.TipoServicioBasico=Context.ServiciosBasicos.Find(medidor.TipoServicioBasico.Id);
            medidor.Unidad = _common.TraePersona().Unidad;
            Context.Medidores.Add(medidor);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Medidor");
            return RedirectToAction("Index", "Medidores");
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            var medidor = Context.Medidores.Find(id);
            medidor.FechaBaja = DateTime.Now;
            Context.Medidores.Update(medidor);
            Context.SaveChanges();
            return RedirectToAction("Index", "Medidores");
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            ViewBag.Servicios = Context.ServiciosBasicos.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var medidor = Context.Medidores.Find(id);
            return PartialView(medidor);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Edit(Medidores medidor)
        {
            var d = Context.Medidores.Find(medidor.Id);
            d.TipoServicioBasico = Context.ServiciosBasicos.Find(medidor.TipoServicioBasico.Id);
            d.DiasFrecuenciaFacturacion = medidor.DiasFrecuenciaFacturacion;
            d.Nombre = medidor.Nombre;
            d.UnidadMedidaConsumo = medidor.UnidadMedidaConsumo;
            Context.Medidores.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se modifico corretamente el Medidor");
            return RedirectToAction("Index", "Medidores");
        }
    }
}
