using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System.Threading.Tasks;
using System;
using DAL.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MAE.Controllers
{
    public class EstructurasProgramaticasController : BaseController
    {
        public EstructurasProgramaticasController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ViewBag.Ejercicios = Context.Ejercicios.OrderByDescending(x => x.Ejercicio).Select(g => new SelectListItem() { Text = g.Ejercicio.ToString(), Value = g.Id.ToString()});
            return View();
        }
        [ValidarPermisos]
        public IActionResult EstructurasProgramaticasDataTable(int ejercicioId)
        {
            //var persona = _common.TraePersona();
            //pasamos los datos correspondientes al DTO
            var estructurasProgramaticas = Context.EstructurasProgramaticas.Where(x => x.FechaBaja == null && x.Ejercicio.Id == ejercicioId).OrderBy(x => x.FuenteFinanciamiento.Codigo).Select(x => new EstructurasProgramaticasDTO {
                Id = x.Id,
                FF = x.FuenteFinanciamiento.Codigo,
                Programa = x.Actividades.SubProgramas.Programa.Codigo,
                SubPrograma =x.Actividades.SubProgramas.Codigo,
                Actividad = x.Actividades.Codigo,
                Proyecto = x.Obra.Proyectos.Codigo,
                Obra = x.Obra.Codigo,
                ActividadInterna = x.ActividaInterna.Codigo,
                UbicacionGeografica = x.UbicacionGeografica.Codigo,
                Moneda = x.Moneda.Codigo,
                Ejercicio = x.Ejercicio.ToString()
            });
            return DataTable(estructurasProgramaticas);
        }

        [ValidarPermisos]
        public ActionResult _Create()
        {
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(EstructurasProgramaticas estructurasProgramaticas)
        {
            try
            {

                ModelState.Remove("Id");

                if (ModelState.IsValid)
                {
                    Context.EstructurasProgramaticas.Add(estructurasProgramaticas);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se cargo correctamente la Estructura Programática");
                    return RedirectToAction("Index", "EstructurasProgramaticas");
                }
                else
                {
                    return PartialView(estructurasProgramaticas);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al agregar la Estructura Programática. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "EstructurasProgramaticas");
            }
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            try
            {
                var estructurasProgramaticas = Context.EstructurasProgramaticas.Find(id);
                estructurasProgramaticas.FechaBaja = DateTime.Now;
                estructurasProgramaticas.UsuarioBaja = _common.TraePersona();

                Context.EstructurasProgramaticas.Update(estructurasProgramaticas);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("Index", "EstructurasProgramaticas");

            }
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            var estructurasProgramaticas = Context.EstructurasProgramaticas.Find(id);
            ViewBag.FuenteFinanciamiento = Context.FuentesFinanciamiento.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.Ejercicios = Context.Ejercicios.OrderBy(x => x.Ejercicio).Select(g => new SelectListItem() { Text = g.Ejercicio.ToString(), Value = g.Id.ToString() });
            ViewBag.Actividades = Context.Actividades.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.SubProgramas.Programa.Codigo.ToString() + " - " + g.SubProgramas.Codigo, Value = g.Id.ToString()});
            ViewBag.ActividadesInternas = Context.ActividadesInternas.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.Nombre.ToString(), Value = g.Id.ToString() });
            ViewBag.Obras = Context.Obras.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text=g.Codigo.ToString()+ " - " + g.Nombre.ToString(), Value = g.Id.ToString()});
            ViewBag.Monedas = Context.Monedas.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.Nombre.ToString(), Value = g.Id.ToString()});            
            ViewBag.UbicacionesGeograficas = Context.UbicacionesGeograficas.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.Nombre.ToString(), Value = g.Id.ToString() } );
            return PartialView(estructurasProgramaticas);
        }
        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Edit(EstructurasProgramaticas estructurasProgramaticas)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var d = Context.EstructurasProgramaticas.Find(estructurasProgramaticas.Id);
                    d.FuenteFinanciamiento = Context.FuentesFinanciamiento.Find(estructurasProgramaticas.FuenteFinanciamiento.Id);
                    d.Ejercicio = Context.Ejercicios.Find(estructurasProgramaticas.Ejercicio.Id);
                    d.Actividades = Context.Actividades.Find(estructurasProgramaticas.Actividades.Id);
                    d.ActividaInterna = Context.ActividadesInternas.Find(estructurasProgramaticas.ActividaInterna.Id);
                    d.Obra = Context.Obras.Find(estructurasProgramaticas.Obra.Id);
                    d.Moneda = Context.Monedas.Find(estructurasProgramaticas.Moneda.Id);
                    d.SubPrograma.Programa = Context.Programas.Find(estructurasProgramaticas.SubPrograma.Programa.Id);
                    d.SubPrograma = Context.SubProgramas.Find(estructurasProgramaticas.SubPrograma.Id);
                    d.UbicacionGeografica = Context.UbicacionesGeograficas.Find(estructurasProgramaticas.UbicacionGeografica.Id);
                    d.FechaBaja = estructurasProgramaticas.FechaBaja;
                    d.UsuarioBaja = Context.Personas.Find(estructurasProgramaticas.UsuarioBaja.Id);

                    Context.EstructurasProgramaticas.Update(d);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se modifico corretamente la Estructura Programática");
                    return RedirectToAction("Index", "EstructurasProgramaticas");
                

                }
                else
                {
                    return PartialView(estructurasProgramaticas);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al modificar la Estructura Programática. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "EstructurasProgramaticas");
            }
        }

    }
}
