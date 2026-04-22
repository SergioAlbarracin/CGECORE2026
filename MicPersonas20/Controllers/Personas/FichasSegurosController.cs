using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System;
using DAL.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.OData;
using DAL.Services;

namespace MicPersonas20.Controllers
{  
    public class FichasSegurosController : BaseController
    {
        public FichasSegurosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult FichasSegurosDataTable()
        {
            var persona = _common.TraePersona();
            var liquidaciones = Context.FichasSeguros.Where(x=>x.Persona.Id==persona.Id && x.FechaHora!=null).Select(x=> new FichasSegurosListaDTO {Token=x.Token,Id=x.Id,Calle=x.Calle,CodigoPostal=x.CodigoPostal,Departamento=x.Departamento,FechaHora=Convert.ToDateTime(x.FechaHora),Localidad=x.Localidad,Numero=x.Numero,Piso=x.Piso,Provincia=x.Provincia, Rechazado = x.MotivoRechazo == null ? null : "Rechazado: " + x.MotivoRechazo, Firmado = x.FirmaOlograficaS1 != null ? true : false }).AsQueryable();
            return DataTable(liquidaciones);
        }

        [ValidarPermisos]
        public IActionResult _Create()
        {
            var persona = _common.TraePersona();
            var ficha = Context.FichasSeguros.FirstOrDefault(x => x.Persona.Id == persona.Id && x.PDF==null);
            if (ficha==null)
            {
                ficha = new FichasSeguros();
                ficha.Persona = persona;
                ficha.Token = common.GenerarToken(10);
                Context.FichasSeguros.Add(ficha);
                Context.SaveChanges();
            }
            ViewBag.Token = ficha.Token;
            return PartialView();
        }

        [ValidarPermisos]
        public IActionResult _VerFicha(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeFicha(int Id)
        {
            return new FileContentResult(Context.FichasSeguros.Find(Id).PDF, "application/pdf");
        }

        [ValidarPermisos]
        public IActionResult _VerFirma(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeFirma(int Id)
        {
            return File(Context.FichasSeguros.Find(Id).FirmaOlografica, "image/jpeg");
        }
    }
}