using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using MicPersonas20.Services;
using System.Linq;
using System;
using Microsoft.AspNetCore.Http;
using System.Drawing;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class AsignaDependenciasController : BaseController
    {
        ApiMicPersonas20 api = new ApiMicPersonas20();
        public AsignaDependenciasController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public async System.Threading.Tasks.Task<ActionResult> Index()
        {
            var persona = _common.TraePersona();
            var dependencia = Context.DependenciasULH.FirstOrDefault(x => x.ULH.Id == persona.Unidad.ULH.Id && x.UnidadPrincipal == true && x.FechaBaja == null);
            if (dependencia==null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Crear Dependencias Antes de Poder Asignar Personas!!!");
                return View();
            }
            if (persona.Dependencia==null)
            {
                persona.Dependencia = dependencia;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            var sindependencia = Context.Personas.Where(x => x.Unidad.ULH.Id==persona.Unidad.ULH.Id && (x.Dependencia == null || x.Dependencia.ULH.Id != persona.Dependencia.ULH.Id));
            await sindependencia.ForEachAsync((x => x.Dependencia = dependencia));
            Context.SaveChanges();
            ViewBag.Dependencias = Context.DependenciasULH.Where(x => x.ULH.Id == persona.Unidad.ULH.Id && x.FechaBaja==null).OrderByDescending(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return View();
        }
        [ValidarPermisos]
        public IActionResult AsignaDependenciasDataTable(int DependenciaId)
        {
            var persona = _common.TraePersona();
            var personas = Context.Personas.Where(x => x.Baja== null && x.NOU > 0 && x.FechaAltaProvisoria==null && x.Unidad.ULH.Id == persona.Unidad.ULH.Id && (DependenciaId == 0 || x.Dependencia.Id == DependenciaId)).Select(x => new PersonalDependenciasDTO { Apellido = x.Apellido, Categoria = x.Categoria.Abreviatura, Nombres = x.Nombres, Unidad = x.Unidad.Nombre, Dependencia = x.Dependencia.Nombre, DNI = x.DNI.ToString(), Id = x.Id }).OrderBy(x=>x.Apellido).ThenBy(x=>x.Nombres);
            return DataTable(personas);
        }
        [ValidarPermisos]
        public ActionResult _AsignaDependencia(Int64 Id)
        {
            var persona = _common.TraePersona();
            ViewBag.Dependencias = Context.DependenciasULH.Where(x => x.ULH.Id == persona.Unidad.ULH.Id && x.FechaBaja==null).OrderByDescending(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var legajo = Context.Personas.Find(Id);
            return PartialView(legajo);

        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _AsignaDependencia(Personas persona)
        {
            var d = Context.Personas.Find(persona.Id);
            d.Dependencia = Context.DependenciasULH.Find(persona.Dependencia.Id);
            Context.Personas.Update(d);
            Context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}