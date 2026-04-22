using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System;
using Microsoft.AspNetCore.Identity;

namespace EspacioSAF20.Controllers
{
    public class ActualizaDatosSAFController : BaseController
    {
        public ActualizaDatosSAFController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            DAL.Models.SAF saf = _common.TraePersona().Unidad.SAF;
            return View("DatosSAF",saf);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult UpdateSAF(DAL.Models.SAF saf,Int64 JSAFId,Int64 EncSAFId,Int64 EncPreId)
        {
            DAL.Models.SAF safmodifica = _common.TraePersona().Unidad.SAF;
            safmodifica.eMail = saf.eMail;
            if (EncPreId>0)
            {
                safmodifica.EncPre = Context.Personas.Find(EncPreId);
            }
            if (EncSAFId > 0)
            {
                safmodifica.EncSAF = Context.Personas.Find(EncSAFId);
            }
            if (JSAFId > 0)
            {
                safmodifica.JefeSAF = Context.Personas.Find(JSAFId);
            }
            safmodifica.Telefono = saf.Telefono;
            safmodifica.Whatsapp1 = saf.Whatsapp1;
            safmodifica.Whatsapp2= saf.Whatsapp2;
            safmodifica.Whatsapp3 = saf.Whatsapp3;
            Context.SAF.Update(safmodifica);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Datos SAF Actualizados Correctamente!!!");
            return Redirect("/");
        }
        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
            string apellido = "";
            string nombres = "";
            int DNI = 0;
            Int32.TryParse(Persona.Trim(), out DNI);
            if (DNI == 0)
            {
                if (Persona.Contains(","))
                {
                    apellido = Persona.Split(',')[0].Trim();
                    nombres = Persona.Split(',')[1].Trim();
                }
                else
                {
                    apellido = Persona;
                    nombres = "";
                }
                var personas = Context.Personas.Where(x => x.Apellido.Contains(apellido) && x.Nombres.Contains(nombres)).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.Personas.Where(x => x.DNI == DNI).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
    }
}