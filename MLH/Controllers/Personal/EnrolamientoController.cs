using Commons.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using System.Linq;
using DAL.Models;
using DAL.Security;
using System;
using Microsoft.AspNetCore.Http;

namespace MicPersonas20.Controllers
{
    public class EnrolamientoController : BaseController
    {
        public EnrolamientoController(MicPersonas20Context context, IHostingEnvironment env) : base(context, env)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }

        [ValidarPermisos]
        public IActionResult EnrolamientoDataTable()
        {
            Personas persona = _common.TraePersona();
            var personas = Context.Personas.Where(x => x.Unidad.Id == persona.Unidad.Id).Select(x=> new EnrolamientoDTO {Id=x.Id,DNI=x.DNI.ToString(),Apellido=x.Apellido,Nombres=x.Nombres,Categoria=x.Categoria.Abreviatura,Estado=x.EstadoDevice(),EstadoId=x.EstadoDeviceId(),NOU=x.NOU.ToString(),Unidad=x.Unidad.Abreviatura }).AsQueryable();
            return DataTable(personas);
        }
        [ValidarPermisos]
        [HttpGet]
        public ActionResult _Enrolar(Int64 Id)
        {
            var persona = Context.Personas.Find(Id);
            persona.DeviceEnrolado = persona.Device;
            Context.Update(persona);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, persona.Apellido+", "+persona.Nombres+" - Enrolado");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public ActionResult _Baja(Int64 Id)
        {
            var persona = Context.Personas.Find(Id);
            persona.DeviceEnrolado = null;
            Context.Update(persona);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, persona.Apellido + ", " + persona.Nombres + " - Baja");
            return RedirectToAction("Index");
        }
    }
}