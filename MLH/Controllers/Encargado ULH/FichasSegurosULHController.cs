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
    public class FichasSegurosULHController : BaseController
    {
        public FichasSegurosULHController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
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
            var liquidaciones = Context.FichasSeguros.Where(x=>x.Persona.Unidad.ULH.Id==persona.Unidad.ULH.Id || persona.Perfil.NivelEjercito==true || persona.EsAdministrador==true).Select(x=> new FichasSegurosListaDTO {Token=x.Token,Id=x.Id,Calle=x.Calle,CodigoPostal=x.CodigoPostal,Departamento=x.Departamento,FechaHora=Convert.ToDateTime(x.FechaHora),Localidad=x.Localidad,Numero=x.Numero,Piso=x.Piso,Provincia=x.Provincia,Apellido=x.Persona.Apellido,Categoria=x.Persona.Categoria.Abreviatura,DNI=x.Persona.DNI.ToString(),Nombres=x.Persona.Nombres,Unidad=x.Persona.Unidad.Codigo+" - "+x.Persona.Unidad.Abreviatura,Rechazado=x.MotivoRechazo==null?null:"Rechazado: "+x.MotivoRechazo ,Firmado=x.FirmaOlograficaS1!=null?true:false}).AsQueryable();
            return DataTable(liquidaciones);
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