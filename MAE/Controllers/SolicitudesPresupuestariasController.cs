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
    public class SolicitudesPresupuestariasController : BaseController
    {
        public SolicitudesPresupuestariasController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ViewBag.Ejercicios = Context.Ejercicios.OrderByDescending(x => x.Ejercicio).Select(g => new SelectListItem() { Text = g.Ejercicio.ToString(), Value = g.Id.ToString()});
            return View();
        }
        public IActionResult IndexRenglones(int Id)
        {
            @ViewBag.CabeceraId = Id;
            var cabecera = Context.SolicitudesPresupuestarias.Find(Id);
            if (cabecera.Estado.Id==1)
            {
                ViewBag.PermiteEditar = true;
            }
            else
            {
                ViewBag.PermiteEditar = false;
            }
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult SolicitudesPresupestariasDataTable(int ejercicioId)
        {
            var persona = _common.TraePersona();
            var solicitudesPresupuestarias = Context.SolicitudesPresupuestarias
                .Where(x => x.FechaBaja == null && x.Ejercicio.Id == ejercicioId && x.SAF.Id== persona.Unidad.SAF.Id)
                .OrderBy(x => x.Id)
                .Select(x => new SolicitudesPresupuestariasDTO
                {
                    Id = x.Id,
                    Tipo = x.Tipo.Nombre,
                    Estado = x.Estado.Nombre,
                    Descripcion = x.Descripcion,
                    Fecha = x.FechaHora
                });
            return DataTable(solicitudesPresupuestarias);
        }
        [ValidarPermisos]
        public IActionResult SolicitudesPresupestariasRenglonesDataTable(int id)
        {
            var renglones = Context.SolicitudesPresupuestariasRenglones.Where(x => x.Cabecera.Id == id).OrderBy(x => x.Estructura.FuenteFinanciamiento.Codigo).ThenBy(x => x.Estructura.SubPrograma.Programa.Codigo).Select(x => new SolicitudesPresupuestariasRenglonesDTO { Actividad=x.Estructura.Actividades.Codigo,ActividadInterna=x.Estructura.ActividaInterna.Codigo,Compromiso=x.Compromiso,Credito=x.Credito,DevengadoMes1=x.DevengadoMes1,DevengadoMes2=x.DevengadoMes2,DevengadoMes3=x.DevengadoMes3,FF=x.Estructura.FuenteFinanciamiento.Codigo,Id=x.Id,Moneda=x.Estructura.Moneda.Codigo,Obra=x.Estructura.Obra.Codigo,Programa=x.Estructura.SubPrograma.Programa.Codigo,Proyecto=x.Estructura.Obra.Proyectos.Codigo,SubPrograma=x.Estructura.SubPrograma.Codigo,Tarea=x.Estructura.Tareas.Codigo,UbicacionGeografica=x.Estructura.UbicacionGeografica.Codigo });
            return DataTable(renglones);
        }

        [ValidarPermisos]
        public ActionResult _Create()
        {
            ViewBag.TiposSolicitudes = Context.TiposSolicitudesPresupuestarias.Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var solicitud = new SolicitudesPresupuestarias();
            solicitud.FechaHora = DateTime.Now;
            return PartialView(solicitud);
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(SolicitudesPresupuestarias solicitudesPresupuestarias)
        {
            try
            {
                ModelState.Remove("Id");

                if (ModelState.IsValid)
                {
                    solicitudesPresupuestarias.UsuarioSAF = _common.TraePersona();
                    solicitudesPresupuestarias.SAF = solicitudesPresupuestarias.UsuarioSAF.Unidad.SAF;
                    solicitudesPresupuestarias.Tipo = Context.TiposSolicitudesPresupuestarias.Find(solicitudesPresupuestarias.Tipo.Id);
                    solicitudesPresupuestarias.Ejercicio = Context.Ejercicios.FirstOrDefault(x => x.Ejercicio == DateTime.Today.Year);
                    solicitudesPresupuestarias.Estado = Context.EstadosSolicitudesPresupuestarias.Find(1);
                    Context.SolicitudesPresupuestarias.Add(solicitudesPresupuestarias);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se cargo correctamente la Solicitud Presupuestaria");
                    return RedirectToAction("Index", "SolicitudesPresupuestarias");
                }
                else
                {
                    return PartialView(solicitudesPresupuestarias);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al agregar la Solicitud Presupuestaria. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "SolicitudesPresupuestarias");
            }
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            try
            {
                var solicitudesPresupuestarias = Context.SolicitudesPresupuestarias.Find(id);
                solicitudesPresupuestarias.FechaBaja = DateTime.Now;
                solicitudesPresupuestarias.UsuarioBaja = _common.TraePersona();

                Context.SolicitudesPresupuestarias.Update(solicitudesPresupuestarias);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("Index", "SolicitudesPresupuestarias");
            }
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            var solicitudesPresupuestarias = Context.SolicitudesPresupuestarias.Find(id);
            ViewBag.TiposSolicitudes = Context.TiposSolicitudesPresupuestarias.Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(solicitudesPresupuestarias);
        }
        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Edit(SolicitudesPresupuestarias solicitudesPresupuestarias)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var d = Context.SolicitudesPresupuestarias.Find(solicitudesPresupuestarias.Id);
                    d.Id = solicitudesPresupuestarias.Id;
                    d.FechaHora = solicitudesPresupuestarias.FechaHora;
                    d.Tipo = Context.TiposSolicitudesPresupuestarias.Find(solicitudesPresupuestarias.Tipo.Id);
                    d.Descripcion = solicitudesPresupuestarias.Descripcion;
                    d.UsuarioSAF = _common.TraePersona();
                    Context.SolicitudesPresupuestarias.Update(d);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se modifico corretamente la Solicitud Presupuestarias");
                    return RedirectToAction("Index", "SolicitudesPresupuestarias");
                

                }
                else
                {
                    return PartialView(solicitudesPresupuestarias);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al modificar la Solicitud Presupuestaria. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "SolicitudesPresupuestarias");
            }
        }
        [ValidarPermisos]
        public ActionResult _CreateRenglon(int Id, bool CopiaAnterior)
        {
            SolicitudesPresupuestariasRenglones renglon = new SolicitudesPresupuestariasRenglones();
            var cabecera = Context.SolicitudesPresupuestarias.Find(Id);
            renglon.Cabecera = cabecera;
            SolicitudesPresupuestariasRenglonesDTO renglonnuevo = new SolicitudesPresupuestariasRenglonesDTO();
            var ultimorenglon = Context.SolicitudesPresupuestariasRenglones.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Cabecera.Id == Id);
            if (CopiaAnterior == true && ultimorenglon != null)
            {
                renglon.Estructura = ultimorenglon.Estructura;
                renglonnuevo.FF = renglon.Estructura.FuenteFinanciamiento.Codigo;
                renglonnuevo.Actividad = renglon.Estructura.Actividades.Codigo;
                renglonnuevo.ActividadInterna = renglon.Estructura.ActividaInterna.Codigo;
                renglonnuevo.Moneda = renglon.Estructura.Moneda.Codigo;
                renglonnuevo.Obra = renglon.Estructura.Obra.Codigo;
                renglonnuevo.Programa = renglon.Estructura.SubPrograma.Programa.Codigo;
                renglonnuevo.Proyecto = renglon.Estructura.Obra.Proyectos.Codigo;
                renglonnuevo.SubPrograma = renglon.Estructura.SubPrograma.Codigo;
                renglonnuevo.Tarea = renglon.Estructura.Tareas.Codigo;
                renglonnuevo.UbicacionGeografica = renglon.Estructura.UbicacionGeografica.Codigo;
            }
            else
            {
                renglonnuevo.FF = Context.FuentesFinanciamiento.OrderBy(x => x.Codigo).FirstOrDefault().Codigo;
                renglonnuevo.Programa = Context.EstructurasProgramaticas.FirstOrDefault(x => x.FuenteFinanciamiento.Codigo == renglonnuevo.FF).SubPrograma.Programa.Codigo;
                renglonnuevo.SubPrograma = Context.EstructurasProgramaticas.FirstOrDefault(x => x.FuenteFinanciamiento.Codigo == renglonnuevo.FF && x.SubPrograma.Programa.Codigo == renglonnuevo.Programa).SubPrograma.Codigo;
            }
            return PartialView(renglon);
        }
        [ValidarPermisos]
        public ActionResult _EditRenglon(int Id)
        {
            var renglon = Context.SolicitudesPresupuestariasRenglones.Find(Id);
            return PartialView(renglon);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _CreateRenglon(SolicitudesPresupuestariasRenglones renglon)
        {
            var cabecera = Context.SolicitudesPresupuestarias.Find(renglon.Cabecera.Id);
            renglon.Id = 0;
            renglon.Cabecera = cabecera;
            Context.SolicitudesPresupuestariasRenglones.Add(renglon);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Renglon");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _EditRenglon(SolicitudesPresupuestariasRenglones renglon)
        {
            var d = Context.SolicitudesPresupuestariasRenglones.Find(renglon.Id);
            d.Compromiso = renglon.Compromiso;
            d.Credito = renglon.Credito;
            d.Descripcion = renglon.Descripcion;
            d.DevengadoMes1 = renglon.DevengadoMes1;
            d.DevengadoMes2 = renglon.DevengadoMes2;
            d.DevengadoMes3 = renglon.DevengadoMes3;
            d.Estructura = Context.EstructurasProgramaticas.Find(renglon.Estructura.Id);
            Context.SolicitudesPresupuestariasRenglones.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se actualizo correctamente el Renglon");
            return Ok();
        }
    }
}