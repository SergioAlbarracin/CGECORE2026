using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class ActualizaDatosULHController : BaseController
    {
        public ActualizaDatosULHController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ULH ulh = _common.TraePersona().Unidad.ULH;
            return View("DatosULH",ulh);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult UpdateULH(ULH ulh,Int64 JSAFId,Int64 EncULHId,Int64 AuxULHId)
        {
            ULH ulhmodifica = _common.TraePersona().Unidad.ULH;
            ulhmodifica.eMail = ulh.eMail;
            if (AuxULHId>0)
            {
                ulhmodifica.AuxULH = Context.Personas.Find(AuxULHId);
            }
            if (EncULHId > 0)
            {
                ulhmodifica.EncULH = Context.Personas.Find(EncULHId);
            }
            if (JSAFId > 0)
            {
                ulhmodifica.JefeSAF = Context.Personas.Find(JSAFId);
            }
            ulhmodifica.Telefonos = ulh.Telefonos;
            ulhmodifica.Whatsapp1 = ulh.Whatsapp1;
            ulhmodifica.Whatsapp2= ulh.Whatsapp2;
            Context.ULH.Update(ulhmodifica);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Datos ULH Actualizados Correctamente!!!");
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