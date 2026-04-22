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
using System.Runtime.ConstrainedExecution;

namespace MicPersonas20.Controllers
{
    public class FirmaFichasSegurosController : BaseController
    {
        public FirmaFichasSegurosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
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
            bool solounidad = false;
            if (persona.Unidad.ULH.Codigo == persona.Unidad.Codigo)
            {
                solounidad = true;
            }
            var liquidaciones = Context.FichasSeguros.Where(x=>(x.Persona.Unidad.ULH.Id==persona.Unidad.ULH.Id && solounidad==false) || (x.Persona.Unidad.Id==persona.Unidad.Id && solounidad==true) || persona.Perfil.NivelEjercito==true || persona.EsAdministrador==true).Select(x=> new FichasSegurosListaDTO {Token=x.Token,Id=x.Id,Calle=x.Calle,CodigoPostal=x.CodigoPostal,Departamento=x.Departamento,FechaHora=Convert.ToDateTime(x.FechaHora),Localidad=x.Localidad,Numero=x.Numero,Piso=x.Piso,Provincia=x.Provincia,Apellido=x.Persona.Apellido,Categoria=x.Persona.Categoria.Abreviatura,DNI=x.Persona.DNI.ToString(),Nombres=x.Persona.Nombres,Unidad=x.Persona.Unidad.Codigo+" - "+x.Persona.Unidad.Abreviatura,Rechazado=x.MotivoRechazo==null?null:"Rechazado: "+x.MotivoRechazo ,Firmado=x.FirmaOlograficaS1!=null?true:false}).AsQueryable();
            return DataTable(liquidaciones);
        }

        [ValidarPermisos]
        public IActionResult _FirmaFicha(int Id)
        {
            var persona = _common.TraePersona();
            var ficha = Context.FichasSeguros.Find(Id);
            ficha.FirmanteS1 = persona;
            Context.FichasSeguros.Update(ficha);
            Context.SaveChanges();
            ViewBag.Token = ficha.Token;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _RechazaFicha(int Id)
        {
            var persona = _common.TraePersona();
            var ficha = Context.FichasSeguros.Find(Id);
            return PartialView(ficha);
        }
        [HttpPost]
        [ValidarPermisos]
        public IActionResult _RechazaFicha(FichasSeguros ficha)
        {
            var persona = _common.TraePersona();
            var d = Context.FichasSeguros.Find(ficha.Id);
            d.FechaRechazo = DateTime.Now;
            d.FirmanteS1 = persona;
            d.MotivoRechazo = ficha.MotivoRechazo;
            Context.FichasSeguros.Update(d);
            Context.SaveChanges();
            string html = "";
            html = "<br/>Estimado: " + d.Persona.Apellido + ", " + d.Persona.Nombres + "<br/><br/>";
            html += "Su ficha de seguro ha sido rechazada por el área de personal por el siguiente motivo: "+d.MotivoRechazo+"<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(d.Persona.Email, "Rechazo Ficha De Seguro", html, "");
            if (d.Persona.Whatsapp != null)
            {
                var datos = Context.DatosBNA.FirstOrDefault();
                common.EnviaWhatsApp(d.Persona.Whatsapp, datos.LineaWateo, datos.TokenMateo, "Su ficha de seguro ha sido rechazada por el área de personal por el siguiente motivo: "+d.MotivoRechazo, null, null, "", null);
            }
            return RedirectToAction("Index");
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

    }
}